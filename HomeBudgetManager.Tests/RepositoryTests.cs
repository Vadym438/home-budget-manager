using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Tests;

/// <summary>
/// Testy warstwy danych na tymczasowej bazie SQLite w pliku.
/// Każdy test dostaje własną bazę, która jest usuwana po jego zakończeniu.
/// </summary>
public sealed class RepositoryTests : IDisposable
{
    private readonly string _databasePath;
    private readonly Repository _repository;

    /// <summary>Tworzy tymczasową bazę danych z kompletnym schematem.</summary>
    public RepositoryTests()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"hbm-test-{Guid.NewGuid():N}.db");

        var database = new Database(_databasePath);
        database.Initialize();

        _repository = new Repository(database);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();

        foreach (var suffix in new[] { string.Empty, "-wal", "-shm" })
        {
            try
            {
                var path = _databasePath + suffix;
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (IOException)
            {
                // Pozostawiony plik tymczasowy nie może wywrócić testu.
            }
            catch (UnauthorizedAccessException)
            {
                // j.w.
            }
        }
    }

    [Fact]
    public void BazaPoInicjalizacji_ZawieraPodstawoweKategorie()
    {
        var categories = _repository.GetCategories();

        Assert.NotEmpty(categories);
        Assert.Contains(categories, item => item.Kind == CategoryKind.Expense);
        Assert.Contains(categories, item => item.Kind == CategoryKind.Income);
    }

    [Fact]
    public void KategoriaMozeBycDodanaZmienionaIUsunieta()
    {
        var category = _repository.AddCategory("Dziecko", CategoryKind.Expense);
        Assert.Contains(_repository.GetCategories(), item => item.Id == category.Id);

        category.Name = "Dzieci";
        _repository.UpdateCategory(category);
        Assert.Contains(_repository.GetCategories(), item => item.Name == "Dzieci");

        _repository.DeleteCategory(category.Id);
        Assert.DoesNotContain(_repository.GetCategories(), item => item.Id == category.Id);
    }

    [Fact]
    public void WydatekZmniejszaSaldoPortfela()
    {
        var wallet = _repository.AddWallet("Gotówka", WalletType.Cash, Money.Of(1000m));
        var category = ExpenseCategory();

        _repository.AddTransaction(new Expense(Money.Of(250.75m), category.Id, DateTime.Today, "Zakupy", wallet.Id));

        Assert.Equal(749.25m, _repository.GetWallets().Single().Balance.Value);
    }

    [Fact]
    public void PrzychodZwiekszaSaldoPortfela()
    {
        var wallet = _repository.AddWallet("Rachunek", WalletType.BankAccount, Money.Of(100m));
        var category = IncomeCategory();

        _repository.AddTransaction(new Income(Money.Of(500m), category.Id, DateTime.Today, "Premia", wallet.Id));

        Assert.Equal(600m, _repository.GetWallets().Single().Balance.Value);
    }

    [Fact]
    public void ZmianaKwotyOperacji_KorygujeSaldoPortfela()
    {
        var wallet = _repository.AddWallet("Gotówka", WalletType.Cash, Money.Of(1000m));
        var category = ExpenseCategory();

        var transaction = _repository.AddTransaction(
            new Expense(Money.Of(250.75m), category.Id, DateTime.Today, "Zakupy", wallet.Id));

        transaction.Amount = Money.Of(100m);
        _repository.UpdateTransaction(transaction);

        Assert.Equal(900m, _repository.GetWallets().Single().Balance.Value);
    }

    [Fact]
    public void UsuniecieOperacji_CofaWpływNaSaldoPortfela()
    {
        var wallet = _repository.AddWallet("Gotówka", WalletType.Cash, Money.Of(1000m));
        var category = ExpenseCategory();

        var transaction = _repository.AddTransaction(
            new Expense(Money.Of(250.75m), category.Id, DateTime.Today, "Zakupy", wallet.Id));

        _repository.DeleteTransaction(transaction.Id);

        Assert.Equal(1000m, _repository.GetWallets().Single().Balance.Value);
    }

    [Fact]
    public void OperacjePozaOkresem_NieSaWczytywane()
    {
        var category = ExpenseCategory();

        _repository.AddTransaction(new Expense(Money.Of(10m), category.Id, new DateTime(2026, 3, 15)));
        _repository.AddTransaction(new Expense(Money.Of(20m), category.Id, new DateTime(2026, 4, 2)));

        var transactions = _repository.GetTransactions(Period.ForMonth(2026, 3));

        Assert.Single(transactions);
        Assert.Equal(10m, transactions[0].Amount.Value);
    }

    [Fact]
    public void WplataNaCel_ZwiekszaZebranaKwote()
    {
        var goal = _repository.AddGoal(new SavingsGoal("Nowy laptop", Money.Of(1000m)));

        var updated = _repository.AddContribution(
            new SavingsContribution(goal.Id, Money.Of(250m), DateTime.Today, "Pierwsza wpłata"));

        Assert.Equal(250m, updated.CurrentAmount.Value);
        Assert.Single(_repository.GetContributions(goal.Id));
    }

    [Fact]
    public void PlanBudzetu_ZapisujePozycjeDlaMiesiaca()
    {
        var category = ExpenseCategory();
        var planned = new Dictionary<int, Money> { [category.Id] = Money.Of(300m) };

        _repository.SaveBudgetPlan("2026-03", planned);

        var saved = _repository.GetBudgetPlan("2026-03");
        Assert.Single(saved);
        Assert.Equal(300m, saved[category.Id].Value);
    }

    /// <summary>Zwraca pierwszą kategorię wydatków.</summary>
    private Category ExpenseCategory()
        => _repository.GetCategories().First(item => item.Kind == CategoryKind.Expense);

    /// <summary>Zwraca pierwszą kategorię przychodów.</summary>
    private Category IncomeCategory()
        => _repository.GetCategories().First(item => item.Kind == CategoryKind.Income);
}
