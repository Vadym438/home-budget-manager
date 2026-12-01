using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Data;

/// <summary>
/// Testy korekty salda portfela: dodanie, edycja i usunięcie operacji
/// muszą odzwierciedlać się w saldzie wskazanego rachunku.
/// </summary>
public class WalletBalanceTests
{
    [Fact]
    public void Dodanie_wydatku_zmniejsza_saldo_portfela()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var wallet = new Wallet("Gotówka") { Balance = Money.Of(500m) };
        Assert.True(wallets.Insert(wallet).Success);

        var result = transactions.Insert(new Expense(Money.Of(120m), categoryId, new DateTime(2026, 3, 10), "Zakupy", wallet.Id));

        Assert.True(result.Success);
        Assert.Equal(380m, wallets.GetById(wallet.Id).Value!.Balance.Value);
    }

    [Fact]
    public void Dodanie_przychodu_zwieksza_saldo_portfela()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Income).Value!.First().Id;

        var wallet = new Wallet("Rachunek") { Balance = Money.Of(500m) };
        Assert.True(wallets.Insert(wallet).Success);

        var result = transactions.Insert(new Income(Money.Of(2000m), categoryId, new DateTime(2026, 3, 10), "Wynagrodzenie", wallet.Id));

        Assert.True(result.Success);
        Assert.Equal(2500m, wallets.GetById(wallet.Id).Value!.Balance.Value);
    }

    [Fact]
    public void Operacja_bez_portfela_nie_zmienia_zadnego_salda()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var wallet = new Wallet("Gotówka") { Balance = Money.Of(500m) };
        Assert.True(wallets.Insert(wallet).Success);

        var result = transactions.Insert(new Expense(Money.Of(120m), categoryId, new DateTime(2026, 3, 10)));

        Assert.True(result.Success);
        Assert.Equal(500m, wallets.GetById(wallet.Id).Value!.Balance.Value);
    }

    [Fact]
    public void Edycja_kwoty_koryguje_saldo_o_roznice()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var wallet = new Wallet("Gotówka") { Balance = Money.Of(500m) };
        Assert.True(wallets.Insert(wallet).Success);

        var expense = new Expense(Money.Of(100m), categoryId, new DateTime(2026, 3, 10), "Zakupy", wallet.Id);
        Assert.True(transactions.Insert(expense).Success);

        expense.Amount = Money.Of(250m);
        var updateResult = transactions.Update(expense);

        Assert.True(updateResult.Success);
        Assert.Equal(250m, wallets.GetById(wallet.Id).Value!.Balance.Value);
    }

    [Fact]
    public void Edycja_zmieniajaca_portfel_przenosi_kwote_miedzy_rachunkami()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var first = new Wallet("Pierwszy") { Balance = Money.Of(500m) };
        var second = new Wallet("Drugi") { Balance = Money.Of(500m) };
        Assert.True(wallets.Insert(first).Success);
        Assert.True(wallets.Insert(second).Success);

        var expense = new Expense(Money.Of(100m), categoryId, new DateTime(2026, 3, 10), "Zakupy", first.Id);
        Assert.True(transactions.Insert(expense).Success);

        expense.WalletId = second.Id;
        Assert.True(transactions.Update(expense).Success);

        Assert.Equal(500m, wallets.GetById(first.Id).Value!.Balance.Value);
        Assert.Equal(400m, wallets.GetById(second.Id).Value!.Balance.Value);
    }

    [Fact]
    public void Usuniecie_operacji_cofa_wplyw_na_saldo()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var wallet = new Wallet("Gotówka") { Balance = Money.Of(500m) };
        Assert.True(wallets.Insert(wallet).Success);

        var expense = new Expense(Money.Of(120m), categoryId, new DateTime(2026, 3, 10), "Zakupy", wallet.Id);
        Assert.True(transactions.Insert(expense).Success);

        var deleteResult = transactions.Delete(expense.Id);

        Assert.True(deleteResult.Success);
        Assert.True(deleteResult.Value);
        Assert.Equal(500m, wallets.GetById(wallet.Id).Value!.Balance.Value);
    }

    [Fact]
    public void Saldo_może_byc_ujemne()
    {
        using var database = new TestDatabase();
        var wallets = new WalletRepository(database.Database);
        var transactions = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        var wallet = new Wallet("Karta kredytowa") { Balance = Money.Of(100m) };
        Assert.True(wallets.Insert(wallet).Success);

        transactions.Insert(new Expense(Money.Of(450m), categoryId, new DateTime(2026, 3, 10), "Zakupy", wallet.Id));

        Assert.Equal(-350m, wallets.GetById(wallet.Id).Value!.Balance.Value);
    }
}
