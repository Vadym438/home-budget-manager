using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy usługi portfeli oraz usługi planu budżetu.
/// </summary>
public class WalletServiceTests
{
    [Fact]
    public void Dodany_portfel_zapisuje_sie_w_bazie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.WalletsService.Add("Gotówka", WalletType.Cash);

        Assert.True(result.Success);
        Assert.True(result.Value!.Id > 0);
        Assert.Equal("Gotówka", result.Value.Name);
        Assert.Equal(WalletType.Cash, result.Value.Type);
    }

    [Fact]
    public void Pusta_nazwa_portfela_jest_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.WalletsService.Add("  ");

        Assert.False(result.Success);
        Assert.Contains("wymagane", result.ErrorMessage);
    }

    [Fact]
    public void Odczyt_portfeli_zwraca_cala_liste()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        context.WalletsService.Add("Gotówka");
        context.WalletsService.Add("Rachunek", WalletType.BankAccount);

        var result = context.WalletsService.GetAll();

        Assert.True(result.Success);
        Assert.Equal(2, result.Value!.Count);
    }
}

/// <summary>
/// Testy usługi planu budżetu: zapis planu wraz z pozycjami i jego usunięcie.
/// </summary>
public class BudgetPlanServiceTests
{
    [Fact]
    public void Plan_z_pozycjami_zapisuje_sie_i_odczytuje()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var plan = new BudgetPlan("2026-03");
        plan.AddItem(new BudgetPlanItem(0, categoryId, Money.Of(1200m)));

        var saveResult = context.PlansService.Save(plan);

        Assert.True(saveResult.Success);
        Assert.True(plan.Id > 0);

        var readResult = context.PlansService.GetByMonth("2026-03");
        Assert.True(readResult.Success);
        Assert.Single(readResult.Value!.Items);
        Assert.Equal(1200m, readResult.Value.Items[0].PlannedAmount.Value);
    }

    [Fact]
    public void Ponowny_zapis_planu_aktualizuje_pozycje()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var plan = new BudgetPlan("2026-03");
        plan.AddItem(new BudgetPlanItem(0, categoryId, Money.Of(1200m)));
        Assert.True(context.PlansService.Save(plan).Success);

        var stored = context.PlansService.GetByMonth("2026-03").Value!;
        stored.Items[0].PlannedAmount = Money.Of(800m);
        var updateResult = context.PlansService.Save(stored);

        Assert.True(updateResult.Success);
        Assert.Equal(800m, context.PlansService.GetByMonth("2026-03").Value!.Items[0].PlannedAmount.Value);
    }

    [Fact]
    public void Pusty_klucz_miesiaca_jest_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.PlansService.Save(new BudgetPlan("  "));

        Assert.False(result.Success);
        Assert.Contains("wymagane", result.ErrorMessage);
    }

    [Fact]
    public void Plan_bez_kategorii_jest_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var plan = new BudgetPlan("2026-03");
        plan.AddItem(new BudgetPlanItem(0, 0, Money.Of(100m)));

        var result = context.PlansService.Save(plan);

        Assert.False(result.Success);
        Assert.Contains("kategori", result.ErrorMessage);
    }

    [Fact]
    public void Usunięcie_planu_kasuje_go_z_bazy()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        var plan = new BudgetPlan("2026-03");
        plan.AddItem(new BudgetPlanItem(0, categoryId, Money.Of(1200m)));
        Assert.True(context.PlansService.Save(plan).Success);

        var result = context.PlansService.Delete("2026-03");

        Assert.True(result.Success);
        Assert.True(result.Value);
        Assert.Null(context.PlansService.GetByMonth("2026-03").Value);
    }
}
