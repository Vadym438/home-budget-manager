using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Core.Services;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy usługi celów oszczędnościowych: wpłaty, postęp realizacji i zestawienia.
/// </summary>
public class SavingsServiceTests
{
    [Fact]
    public void Wplata_zwieksza_zgromadzone_pieniadze()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);

        var result = context.Savings.AddContribution(
            goal.Id,
            Money.Of(400m),
            new DateTime(2026, 3, 1),
            "Pierwsza wpłata");

        Assert.True(result.Success);
        Assert.Equal(400m, result.Value!.CurrentAmount.Value);
        Assert.False(result.Value.IsCompleted);
        Assert.Equal(40m, result.Value.ProgressPercent);
    }

    [Fact]
    public void Wplata_domykajaca_cel_oznacza_go_jako_osiagniety()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);

        context.Savings.AddContribution(goal.Id, Money.Of(400m), new DateTime(2026, 3, 1));
        var result = context.Savings.AddContribution(goal.Id, Money.Of(600m), new DateTime(2026, 3, 2));

        Assert.True(result.Success);
        Assert.Equal(1000m, result.Value!.CurrentAmount.Value);
        Assert.True(result.Value.IsCompleted);
        Assert.Equal(100m, result.Value.ProgressPercent);
    }

    [Fact]
    public void Wplata_o_niepoprawnej_kwocie_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);

        Assert.False(context.Savings.AddContribution(goal.Id, Money.Of(0m), new DateTime(2026, 3, 1)).Success);
        Assert.False(context.Savings.AddContribution(goal.Id, Money.Of(-50m), new DateTime(2026, 3, 1)).Success);
        Assert.False(context.Savings.AddContribution(goal.Id, null!, new DateTime(2026, 3, 1)).Success);
    }

    [Fact]
    public void Wplata_do_nieistniejacego_celu_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.Savings.AddContribution(999, Money.Of(100m), new DateTime(2026, 3, 1));

        Assert.False(result.Success);
        Assert.Contains("999", result.ErrorMessage);
    }

    [Fact]
    public void Wplata_przekraczajaca_dwukrotnosc_kwoty_docelowej_jest_bledem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Celem jest oszczędzanie", Money.Of(100m));
        Assert.True(context.Goals.Insert(goal).Success);

        var result = context.Savings.AddContribution(goal.Id, Money.Of(500m), new DateTime(2026, 3, 1));

        Assert.False(result.Success);
        Assert.Contains("podwójności", result.ErrorMessage);
    }

    [Fact]
    public void Za_dluga_notatka_do_wpłaty_jest_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);

        var result = context.Savings.AddContribution(
            goal.Id,
            Money.Of(100m),
            new DateTime(2026, 3, 1),
            new string('x', 501));

        Assert.False(result.Success);
        Assert.Contains("500 znaków", result.ErrorMessage);
    }

    [Fact]
    public void Zestawienie_celow_pokazuje_poste_p_realizacji()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m), new DateTime(2026, 12, 31));
        Assert.True(context.Goals.Insert(goal).Success);
        context.Savings.AddContribution(goal.Id, Money.Of(250m), new DateTime(2026, 3, 1));

        var result = context.Savings.GetGoals();

        Assert.True(result.Success);
        var summary = Assert.Single(result.Value!);
        Assert.Equal(goal.Id, summary.GoalId);
        Assert.Equal("Nowy laptop", summary.Name);
        Assert.Equal(1000m, summary.Target.Value);
        Assert.Equal(250m, summary.Collected.Value);
        Assert.Equal(750m, summary.Missing.Value);
        Assert.Equal(25m, summary.ProgressPercent);
        Assert.False(summary.IsCompleted);
        Assert.False(summary.IsDeadlineExceeded);
    }

    [Fact]
    public void Zestawienie_aktywnych_celow_pomija_cele_osiagniete()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var done = new SavingsGoal("Zrealizowany cel", Money.Of(100m));
        var active = new SavingsGoal("Cel w trakcie", Money.Of(1000m));
        Assert.True(context.Goals.Insert(done).Success);
        Assert.True(context.Goals.Insert(active).Success);
        context.Savings.AddContribution(done.Id, Money.Of(100m), new DateTime(2026, 3, 1));

        var all = context.Savings.GetGoals();
        var onlyActive = context.Savings.GetGoals(onlyActive: true);

        Assert.True(all.Success);
        Assert.Equal(2, all.Value!.Count);
        Assert.True(onlyActive.Success);
        Assert.Equal("Cel w trakcie", Assert.Single(onlyActive.Value!).Name);
    }

    [Fact]
    public void Zestawienie_pojedynczego_celu_zwraca_stan()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);
        context.Savings.AddContribution(goal.Id, Money.Of(300m), new DateTime(2026, 3, 1));

        var result = context.Savings.GetGoal(goal.Id);

        Assert.True(result.Success);
        Assert.Equal(300m, result.Value!.Collected.Value);
        Assert.Equal(30m, result.Value.ProgressPercent);
    }

    [Fact]
    public void Zestawienie_nieistniejacego_celu_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.Savings.GetGoal(999);

        Assert.False(result.Success);
        Assert.Contains("999", result.ErrorMessage);
    }

    [Fact]
    public void Historia_wplat_zawiera_historie_ze_serwisow()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);

        context.Savings.AddContribution(goal.Id, Money.Of(100m), new DateTime(2026, 3, 1), "Pierwsza");
        context.Savings.AddContribution(goal.Id, Money.Of(200m), new DateTime(2026, 3, 2), "Druga");

        var result = context.Savings.GetContributions(goal.Id);

        Assert.True(result.Success);
        Assert.Equal(2, result.Value!.Count);
        Assert.Equal(200m, result.Value![0].Amount.Value);
    }

    [Fact]
    public void Przekroczony_termin_celu_jest_oznaczony()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Cel z przeszłości", Money.Of(1000m), DateTime.Today.AddDays(-10));
        Assert.True(context.Goals.Insert(goal).Success);

        var result = context.Savings.GetGoals();

        Assert.True(result.Success);
        Assert.True(Assert.Single(result.Value!).IsDeadlineExceeded);
    }
}
