using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Tests.Models;

/// <summary>
/// Testy polimorfizmu transakcji. Kluczowe scenariusze: wywołanie
/// <see cref="Transaction.ApplyTo"/> przez referencję do typu bazowego
/// oraz rozliczenie salda portfela.
/// </summary>
public class TransactionTests
{
    [Fact]
    public void Wydatek_przez_referencje_bazowa_zmniejsza_saldo()
    {
        var wallet = new Wallet("Gotówka") { Balance = Money.Of(500m) };
        Transaction transaction = new Expense(Money.Of(120m), 1, new DateTime(2026, 3, 10), "Zakupy");

        transaction.ApplyTo(wallet);

        Assert.Equal(380m, wallet.Balance.Value);
    }

    [Fact]
    public void Przychod_przez_referencje_bazowa_zwieksza_saldo()
    {
        var wallet = new Wallet("Rachunek") { Balance = Money.Of(500m) };
        Transaction transaction = new Income(Money.Of(120m), 2, new DateTime(2026, 3, 10), "Wynagrodzenie");

        transaction.ApplyTo(wallet);

        Assert.Equal(620m, wallet.Balance.Value);
    }

    [Fact]
    public void Znak_wplywu_odpowiada_rodzajowi_transakcji()
    {
        Transaction expense = new Expense(Money.Of(10m), 1, new DateTime(2026, 3, 10));
        Transaction income = new Income(Money.Of(10m), 2, new DateTime(2026, 3, 10));

        Assert.Equal(-1, expense.Sign);
        Assert.Equal(1, income.Sign);
        Assert.Equal(TransactionKind.Expense, expense.Kind);
        Assert.Equal(TransactionKind.Income, income.Kind);
    }

    [Fact]
    public void Kwota_ze_znakiem_jest_ujemna_dla_wydatku()
    {
        Transaction expense = new Expense(Money.Of(75m), 1, new DateTime(2026, 3, 10));
        Transaction income = new Income(Money.Of(75m), 2, new DateTime(2026, 3, 10));

        Assert.Equal(-75m, expense.SignedValue);
        Assert.Equal(75m, income.SignedValue);
    }

    [Fact]
    public void Kolejne_operacje_akumulują_saldo_w_portfelu()
    {
        var wallet = new Wallet("Gotówka");
        Transaction[] operations =
        [
            new Income(Money.Of(1000m), 2, new DateTime(2026, 3, 1), "Wynagrodzenie"),
            new Expense(Money.Of(250m), 1, new DateTime(2026, 3, 2), "Mieszkanie"),
            new Expense(Money.Of(100m), 3, new DateTime(2026, 3, 3), "Jedzenie")
        ];

        foreach (var operation in operations)
        {
            operation.ApplyTo(wallet);
        }

        Assert.Equal(650m, wallet.Balance.Value);
    }

    [Fact]
    public void Saldo_portfela_może_byc_ujemne()
    {
        var wallet = new Wallet("Karta kredytowa");
        Transaction expense = new Expense(Money.Of(300m), 1, new DateTime(2026, 3, 10));

        expense.ApplyTo(wallet);

        Assert.Equal(-300m, wallet.Balance.Value);
        Assert.False(wallet.Balance.IsPositive);
    }

    [Fact]
    public void Transakcja_obcina_godziny_do_daty()
    {
        var expense = new Expense(Money.Of(10m), 1, new DateTime(2026, 3, 10, 15, 45, 30));

        Assert.Equal(new DateTime(2026, 3, 10), expense.OccurredOn);
    }

    [Fact]
    public void Opis_domyslny_to_pusty_tekst()
    {
        var expense = new Expense(Money.Of(10m), 1, new DateTime(2026, 3, 10));

        Assert.Equal(string.Empty, expense.Description);
        Assert.Equal(string.Empty, expense.Note);
    }
}
