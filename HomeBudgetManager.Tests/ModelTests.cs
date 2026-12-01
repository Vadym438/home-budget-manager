using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Tests;

/// <summary>
/// Testy modeli domenowych: kwoty, przedziały czasowe, polimorfizm transakcji
/// oraz postęp celu oszczędnościowego.
/// </summary>
public sealed class ModelTests
{
    [Fact]
    public void Kwota_DodawanieIOdejmowanie_ZachowujeWartosci()
    {
        var stan = Money.Of(1000m);
        var wydatek = Money.Of(250.75m);

        Assert.Equal(1250.75m, stan.Plus(wydatek).Value);
        Assert.Equal(749.25m, stan.Minus(wydatek).Value);
    }

    [Fact]
    public void Kwota_Formatowanie_UzywaKropkiDziesietnej()
    {
        Assert.Equal("125.75", Money.Of(125.75m).ToString());
    }

    [Fact]
    public void KwotaDodatnia_OdrzucaWartosciNiedodatnie()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.Positive(0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.Positive(-1m));
    }

    [Fact]
    public void PrzedzialMiesiaca_ObejmujeWszystkieDniMiesiaca()
    {
        var period = Period.ForMonth(2026, 3);

        Assert.Equal(new DateTime(2026, 3, 1), period.From);
        Assert.Equal(new DateTime(2026, 3, 31), period.To);
        Assert.Equal(31, period.DaysCount);
        Assert.True(period.Contains(new DateTime(2026, 3, 15)));
        Assert.False(period.Contains(new DateTime(2026, 4, 1)));
    }

    [Fact]
    public void NieprawidlowyKluczMiesiaca_ZglaszaBlad()
    {
        Assert.Throws<FormatException>(() => Period.ForMonth("2026"));
        Assert.Throws<ArgumentException>(() => Period.ForMonth(string.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => Period.ForMonth("2026-13"));
    }

    [Fact]
    public void WydatkiIPrzychody_ZmieniajaSaldoPrzezPolimorfizm()
    {
        var wallet = new Wallet("Gotówka") { Balance = Money.Of(1000m) };
        var wydatek = new Expense(Money.Of(250.75m), 1, DateTime.Today);
        var przychod = new Income(Money.Of(500m), 2, DateTime.Today);

        wydatek.ApplyTo(wallet);
        przychod.ApplyTo(wallet);

        Assert.Equal(1249.25m, wallet.Balance.Value);
        Assert.Equal(-1, wydatek.Sign);
        Assert.Equal(1, przychod.Sign);
        Assert.Equal(TransactionKind.Expense, wydatek.Kind);
        Assert.Equal(TransactionKind.Income, przychod.Kind);
    }

    [Fact]
    public void CofniecieWpływuTransakcji_PrzywracaSaldoPortfela()
    {
        var wallet = new Wallet("Gotówka") { Balance = Money.Of(1000m) };
        var wydatek = new Expense(Money.Of(250.75m), 1, DateTime.Today);

        wydatek.ApplyTo(wallet);
        wydatek.RevertFrom(wallet);

        Assert.Equal(1000m, wallet.Balance.Value);
    }

    [Fact]
    public void CelOszczednosciowy_PoWplacie_ObliczaPostep()
    {
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));

        goal.Apply(Money.Of(250m));

        Assert.Equal(250m, goal.CurrentAmount.Value);
        Assert.Equal(750m, goal.Remaining.Value);
        Assert.Equal(25m, goal.ProgressPercent);
        Assert.False(goal.IsCompleted);
    }

    [Fact]
    public void CelOszczednosciowy_PoOsiagnieciuKwoty_OznaczaCel()
    {
        var goal = new SavingsGoal("Nowy laptop", Money.Of(100m));

        goal.Apply(Money.Of(100m));

        Assert.True(goal.IsCompleted);
        Assert.Equal(100m, goal.ProgressPercent);
    }

    [Fact]
    public void WplataNieDodatnia_NiePrzyjmujeSaldaCelu()
    {
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));

        Assert.Throws<ArgumentException>(() => goal.Apply(Money.Of(0m)));
        Assert.Equal(0m, goal.CurrentAmount.Value);
    }
}
