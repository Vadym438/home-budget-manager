using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Tests.Models;

/// <summary>
/// Testy typu wartościowego <see cref="Money"/> — arytmetyka, porównania i walidacja.
/// </summary>
public class MoneyTests
{
    [Fact]
    public void Of_zachowuje_wartosc_i_pozwala_na_ujemna_kwote()
    {
        var amount = Money.Of(-250.75m);

        Assert.Equal(-250.75m, amount.Value);
        Assert.False(amount.IsPositive);
        Assert.False(amount.IsZero);
    }

    [Fact]
    public void Zero_jest_kwota_zerowa()
    {
        Assert.True(Money.Zero.IsZero);
        Assert.False(Money.Zero.IsPositive);
        Assert.Equal(0m, Money.Zero.Value);
    }

    [Fact]
    public void Positive_odrzuca_wartosc_zero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.Positive(0m));
    }

    [Fact]
    public void Positive_odrzuca_wartosc_ujemna()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.Positive(-0.01m));
    }

    [Fact]
    public void Positive_akceptuje_kwote_dodatnia()
    {
        var amount = Money.Positive(19.99m);

        Assert.Equal(19.99m, amount.Value);
        Assert.True(amount.IsPositive);
    }

    [Fact]
    public void Dodawanie_sumuje_kwoty()
    {
        var sum = Money.Of(10m).Plus(Money.Of(2.50m));

        Assert.Equal(12.50m, sum.Value);
    }

    [Fact]
    public void Odejmowanie_pozwala_ujaemne_saldo()
    {
        var result = Money.Of(100m).Minus(Money.Of(150m));

        Assert.Equal(-50m, result.Value);
        Assert.False(result.IsPositive);
    }

    [Fact]
    public void Mnozenie_przez_wspolczynnik()
    {
        var result = Money.Of(200m).Times(0.5m);

        Assert.Equal(100m, result.Value);
    }

    [Fact]
    public void Operatory_arytmetyczne_dzialaja_tak_samo_jak_metody()
    {
        var left = Money.Of(30m);
        var right = Money.Of(12m);

        Assert.Equal(left.Plus(right).Value, (left + right).Value);
        Assert.Equal(left.Minus(right).Value, (left - right).Value);
    }

    [Fact]
    public void Kwoty_o_tej_samej_wartosci_sa_rowne()
    {
        var first = Money.Of(49.99m);
        var second = Money.Of(49.99m);

        Assert.True(first.Equals(second));
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Kwoty_o_roznych_wartosciach_sa_nierowne()
    {
        var first = Money.Of(49.99m);
        var second = Money.Of(50m);

        Assert.False(first.Equals(second));
        Assert.True(first != second);
    }

    [Fact]
    public void Porownania_operatorskie_dzialaja_poprawnie()
    {
        var mniejsza = Money.Of(10m);
        var wieksza = Money.Of(20m);
        var równa = Money.Of(10m);

        Assert.True(mniejsza < wieksza);
        Assert.True(mniejsza <= wieksza);
        Assert.True(wieksza > mniejsza);
        Assert.True(wieksza >= mniejsza);
        Assert.True(mniejsza <= równa);
        Assert.True(mniejsza >= równa);
    }

    [Fact]
    public void Porownanie_z_wartoscia_nullowa_akceptuje_pusty_obiekt()
    {
        var amount = Money.Of(5m);

        Assert.True(amount.CompareTo(null) > 0);
        Assert.False(amount.Equals(null));
    }

    [Fact]
    public void ToString_zwraca_kwote_z_dziesietnymi_miejscami()
    {
        Assert.Equal("12.50", Money.Of(12.5m).ToString());
    }
}
