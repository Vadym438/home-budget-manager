using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Tests.Data;

/// <summary>
/// Testy repozytoriów na tymczasowej bazie danych — pełny cykl życia rekordu
/// (dodanie, odczyt, aktualizacja, usunięcie) oraz operacje specyficzne
/// dla poszczególnych repozytoriów.
/// </summary>
public class RepositoryTests
{
    [Fact]
    public void Portfel_zapisuje_odczytuje_aktualizuje_i_usuwa_sie()
    {
        using var database = new TestDatabase();
        var repository = new WalletRepository(database.Database);

        var wallet = new Wallet("Gotówka", WalletType.Cash) { Balance = Money.Of(250m) };

        var insertResult = repository.Insert(wallet);
        Assert.True(insertResult.Success);
        Assert.True(wallet.Id > 0);

        var readResult = repository.GetById(wallet.Id);
        Assert.True(readResult.Success);
        Assert.NotNull(readResult.Value);
        Assert.Equal("Gotówka", readResult.Value!.Name);
        Assert.Equal(WalletType.Cash, readResult.Value.Type);
        Assert.Equal(250m, readResult.Value.Balance.Value);

        readResult.Value.Balance = Money.Of(400m);
        var updateResult = repository.Update(readResult.Value);
        Assert.True(updateResult.Success);

        var afterUpdate = repository.GetById(wallet.Id);
        Assert.True(afterUpdate.Success);
        Assert.Equal(400m, afterUpdate.Value!.Balance.Value);

        var deleteResult = repository.Delete(wallet.Id);
        Assert.True(deleteResult.Success);
        Assert.True(deleteResult.Value);

        Assert.False(repository.GetById(wallet.Id).Success);
    }

    [Fact]
    public void Aktualizacja_nieistniejacego_rekortu_zwraca_blad()
    {
        using var database = new TestDatabase();
        var repository = new WalletRepository(database.Database);

        var result = repository.Update(new Wallet("Nieistniejący") { Id = 999 });

        Assert.False(result.Success);
        Assert.Contains("999", result.ErrorMessage);
    }

    [Fact]
    public void Usuwanie_nieistniejacego_rekortu_zwraca_sukces_bez_zmian()
    {
        using var database = new TestDatabase();
        var repository = new WalletRepository(database.Database);

        var result = repository.Delete(999);

        Assert.True(result.Success);
        Assert.False(result.Value);
    }

    [Fact]
    public void Schemat_dostarcza_kategorie_podstawowe()
    {
        using var database = new TestDatabase();
        var repository = new CategoryRepository(database.Database);

        var expenses = repository.GetByKind(CategoryKind.Expense);
        var incomes = repository.GetByKind(CategoryKind.Income);

        Assert.True(expenses.Success);
        Assert.True(incomes.Success);
        Assert.NotEmpty(expenses.Value!);
        Assert.NotEmpty(incomes.Value!);
        Assert.All(expenses.Value!, category => Assert.Equal(CategoryKind.Expense, category.Kind));
        Assert.All(incomes.Value!, category => Assert.Equal(CategoryKind.Income, category.Kind));
    }

    [Fact]
    public void Kategoria_zapisuje_sie_z_kolorem_i_rodzicem()
    {
        using var database = new TestDatabase();
        var repository = new CategoryRepository(database.Database);

        var parent = new ExpenseCategory("Rodzic", color: "#1F6FEB");
        Assert.True(repository.Insert(parent).Success);

        var child = new ExpenseCategory("Podkategoria", parent.Id, "#2DA44E");
        var insertResult = repository.Insert(child);

        Assert.True(insertResult.Success);

        var readResult = repository.GetById(child.Id);
        Assert.True(readResult.Success);
        Assert.Equal("Podkategoria", readResult.Value!.Name);
        Assert.Equal(parent.Id, readResult.Value.ParentId);
        Assert.Equal("#2DA44E", readResult.Value.Color);
        Assert.IsType<ExpenseCategory>(readResult.Value);
    }

    [Fact]
    public void Duplikat_nazwy_kategorii_kończy_sie_błędem_sqlite()
    {
        using var database = new TestDatabase();
        var repository = new CategoryRepository(database.Database);

        Assert.True(repository.Insert(new ExpenseCategory("Powtórka")).Success);

        var result = repository.Insert(new ExpenseCategory("Powtórka"));

        Assert.False(result.Success);
        Assert.True(result.SqliteErrorCode.HasValue);
        Assert.Contains("UNIQUE constraint failed", result.DescribeError());
        Assert.Contains("categories.name", result.DescribeError());
    }

    [Fact]
    public void Transakcje_odtwarzaja_konkretny_typ_przy_odczycie()
    {
        using var database = new TestDatabase();
        var repository = new TransactionRepository(database.Database);
        var categories = new CategoryRepository(database.Database);
        var expenseCategoryId = categories.GetByKind(CategoryKind.Expense).Value!.First().Id;
        var incomeCategoryId = categories.GetByKind(CategoryKind.Income).Value!.First().Id;

        var expense = new Expense(Money.Of(49.99m), expenseCategoryId, new DateTime(2026, 3, 10), "Zakupy");
        var income = new Income(Money.Of(3000m), incomeCategoryId, new DateTime(2026, 3, 11), "Wynagrodzenie");

        Assert.True(repository.Insert(expense).Success);
        Assert.True(repository.Insert(income).Success);

        var readResult = repository.GetById(income.Id);
        Assert.True(readResult.Success);
        Assert.IsType<Income>(readResult.Value);

        var expenseRead = repository.GetById(expense.Id);
        Assert.True(expenseRead.Success);
        Assert.IsType<Expense>(expenseRead.Value);
        Assert.Equal(TransactionKind.Expense, expenseRead.Value!.Kind);
        Assert.Equal(49.99m, expenseRead.Value.Amount.Value);
    }

    [Fact]
    public void Transakcje_filtruja_sie_po_przedziale_czasu()
    {
        using var database = new TestDatabase();
        var repository = new TransactionRepository(database.Database);
        var categoryId = new CategoryRepository(database.Database).GetByKind(CategoryKind.Expense).Value!.First().Id;

        repository.Insert(new Expense(Money.Of(10m), categoryId, new DateTime(2026, 2, 5), "W miesiącu"));
        repository.Insert(new Expense(Money.Of(20m), categoryId, new DateTime(2026, 3, 5), "W miesiącu"));
        repository.Insert(new Expense(Money.Of(30m), categoryId, new DateTime(2026, 4, 5), "Poza przedziałem"));

        var result = repository.GetByPeriod(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Single(result.Value!);
        Assert.Equal(20m, result.Value![0].Amount.Value);
    }

    [Fact]
    public void Transakcje_filtruja_sie_po_kategorii()
    {
        using var database = new TestDatabase();
        var repository = new TransactionRepository(database.Database);
        var categories = new CategoryRepository(database.Database);
        var first = categories.GetByKind(CategoryKind.Expense).Value!.First().Id;
        var second = categories.GetByKind(CategoryKind.Expense).Value![1].Id;

        repository.Insert(new Expense(Money.Of(10m), first, new DateTime(2026, 3, 5)));
        repository.Insert(new Expense(Money.Of(20m), second, new DateTime(2026, 3, 6)));

        var result = repository.GetByCategory(first);

        Assert.True(result.Success);
        Assert.Single(result.Value!);
        Assert.Equal(10m, result.Value![0].Amount.Value);
    }

    [Fact]
    public void Wplata_na_cel_zwieksza_saldo_i_zapisuje_historie()
    {
        using var database = new TestDatabase();
        var repository = new SavingsGoalRepository(database.Database);

        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m), new DateTime(2026, 12, 31));
        Assert.True(repository.Insert(goal).Success);

        var contribution = new SavingsContribution(goal.Id, Money.Of(400m), new DateTime(2026, 3, 1), "Pierwsza wpłata");
        var contributionResult = repository.AddContribution(contribution);

        Assert.True(contributionResult.Success);
        Assert.True(contribution.Id > 0);
        Assert.Equal(400m, contributionResult.Value!.CurrentAmount.Value);
        Assert.False(contributionResult.Value.IsCompleted);

        var second = new SavingsContribution(goal.Id, Money.Of(600m), new DateTime(2026, 3, 2), "Druga wpłata");
        var secondResult = repository.AddContribution(second);

        Assert.True(secondResult.Success);
        Assert.Equal(1000m, secondResult.Value!.CurrentAmount.Value);
        Assert.True(secondResult.Value.IsCompleted);

        var history = repository.GetContributions(goal.Id);
        Assert.True(history.Success);
        Assert.Equal(2, history.Value!.Count);
        Assert.Equal(600m, history.Value![0].Amount.Value);
    }

    [Fact]
    public void Wplata_do_nieistniejacego_celu_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var repository = new SavingsGoalRepository(database.Database);

        var result = repository.AddContribution(new SavingsContribution(999, Money.Of(10m), new DateTime(2026, 3, 1)));

        Assert.False(result.Success);
        Assert.Contains("999", result.ErrorMessage);
    }

    [Fact]
    public void Wplata_wyższa_niz_dwukrotnosc_kwoty_docelowej_jest_bledem()
    {
        using var database = new TestDatabase();
        var repository = new SavingsGoalRepository(database.Database);

        var goal = new SavingsGoal("Celem jest oszczędzanie", Money.Of(100m));
        Assert.True(repository.Insert(goal).Success);

        var result = repository.AddContribution(new SavingsContribution(goal.Id, Money.Of(500m), new DateTime(2026, 3, 1)));

        Assert.False(result.Success);
        Assert.Contains("podwójności", result.ErrorMessage);

        var unchanged = repository.GetById(goal.Id);
        Assert.True(unchanged.Success);
        Assert.Equal(0m, unchanged.Value!.CurrentAmount.Value);
    }

    [Fact]
    public void Plan_budzetu_zapisuje_pozycje_w_jednej_transakcji()
    {
        using var database = new TestDatabase();
        var repository = new BudgetPlanRepository(database.Database);
        var categories = new CategoryRepository(database.Database);
        var first = categories.GetByKind(CategoryKind.Expense).Value!.First().Id;
        var second = categories.GetByKind(CategoryKind.Expense).Value![1].Id;

        var plan = new BudgetPlan("2026-03");
        plan.AddItem(new BudgetPlanItem(0, first, Money.Of(1200m)));
        plan.AddItem(new BudgetPlanItem(0, second, Money.Of(800m)));

        var insertResult = repository.Insert(plan);

        Assert.True(insertResult.Success);
        Assert.True(plan.Id > 0);
        Assert.Equal(2, plan.Items.Count);
        Assert.All(plan.Items, item => Assert.True(item.Id > 0));
        Assert.Equal(2000m, plan.TotalPlanned.Value);

        var byMonth = repository.GetByMonth("2026-03");
        Assert.True(byMonth.Success);
        Assert.Equal(2, byMonth.Value!.Items.Count);
        Assert.Equal(2000m, byMonth.Value.TotalPlanned.Value);

        var byId = repository.GetById(plan.Id);
        Assert.True(byId.Success);
        Assert.Equal(2, byId.Value!.Items.Count);
    }

    [Fact]
    public void Aktualizacja_planu_uzgadnia_zestaw_pozycji()
    {
        using var database = new TestDatabase();
        var repository = new BudgetPlanRepository(database.Database);
        var categories = new CategoryRepository(database.Database);
        var first = categories.GetByKind(CategoryKind.Expense).Value!.First().Id;
        var second = categories.GetByKind(CategoryKind.Expense).Value![1].Id;

        var plan = new BudgetPlan("2026-04");
        plan.AddItem(new BudgetPlanItem(0, first, Money.Of(500m)));
        Assert.True(repository.Insert(plan).Success);

        // Zmiana kwoty wczytanej pozycji nie może tworzyć duplikatu kategorii.
        var stored = repository.GetById(plan.Id).Value!;
        stored.Items[0].PlannedAmount = Money.Of(700m);
        Assert.True(repository.Update(stored).Success);

        var afterAmountChange = repository.GetById(plan.Id);
        Assert.True(afterAmountChange.Success);
        Assert.Single(afterAmountChange.Value!.Items);
        Assert.Equal(700m, afterAmountChange.Value.Items[0].PlannedAmount.Value);

        // Dodanie pozycji dla kolejnej kategorii rozszerza plan.
        var extended = repository.GetById(plan.Id).Value!;
        extended.AddItem(new BudgetPlanItem(extended.Id, second, Money.Of(300m)));
        Assert.True(repository.Update(extended).Success);

        var afterExtension = repository.GetById(plan.Id);
        Assert.True(afterExtension.Success);
        Assert.Equal(2, afterExtension.Value!.Items.Count);
        Assert.Equal(1000m, afterExtension.Value.TotalPlanned.Value);

        // Wyczyszczenie pozycji usuwa je z planu.
        var cleared = repository.GetById(plan.Id).Value!;
        cleared.ClearItems();
        cleared.AddItem(new BudgetPlanItem(cleared.Id, second, Money.Of(900m)));
        Assert.True(repository.Update(cleared).Success);

        var afterClear = repository.GetById(plan.Id);
        Assert.True(afterClear.Success);
        Assert.Single(afterClear.Value!.Items);
        Assert.Equal(second, afterClear.Value.Items[0].CategoryId);
        Assert.Equal(900m, afterClear.Value.Items[0].PlannedAmount.Value);
    }

    [Fact]
    public void Odczyt_planu_dla_nieistniejacego_miesiaca_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var repository = new BudgetPlanRepository(database.Database);

        var result = repository.GetByMonth("2099-12");

        Assert.False(result.Success);
        Assert.Contains("2099-12", result.ErrorMessage);
    }
}
