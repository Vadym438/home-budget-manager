using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Core.Services;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy usługi budżetu: podsumowanie okresu oraz porównanie planu z wykonaniem.
/// </summary>
public class BudgetServiceTests
{
    [Fact]
    public void Podsumowanie_sumuje_przychody_i_wydatki_w_okresie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var period = Period.ForMonth(2026, 3);
        var expenseCategory = context.Categories.GetByKind(CategoryKind.Expense).Value!.First();
        var incomeCategory = context.Categories.GetByKind(CategoryKind.Income).Value!.First();

        context.Transactions.Insert(new Income(Money.Of(3000m), incomeCategory.Id, new DateTime(2026, 3, 5)));
        context.Transactions.Insert(new Expense(Money.Of(500m), expenseCategory.Id, new DateTime(2026, 3, 6)));
        context.Transactions.Insert(new Expense(Money.Of(200m), expenseCategory.Id, new DateTime(2026, 3, 7)));

        var result = context.Budget.GetSummary(period);

        Assert.True(result.Success);
        Assert.Equal(3000m, result.Value!.Income.Value);
        Assert.Equal(700m, result.Value.Expenses.Value);
        Assert.Equal(2300m, result.Value.Balance.Value);
        Assert.Equal(3, result.Value.TransactionCount);
    }

    [Fact]
    public void Podsumowanie_pustego_okresu_zwraca_zera()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.Budget.GetSummary(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Equal(0m, result.Value!.Income.Value);
        Assert.Equal(0m, result.Value.Expenses.Value);
        Assert.Equal(0m, result.Value.Balance.Value);
        Assert.Equal(0, result.Value.TransactionCount);
    }

    [Fact]
    public void Podsumowanie_pomija_operacje_spoza_okresu()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categoryId = context.Categories.GetByKind(CategoryKind.Expense).Value!.First().Id;

        context.Transactions.Insert(new Expense(Money.Of(100m), categoryId, new DateTime(2026, 3, 10)));
        context.Transactions.Insert(new Expense(Money.Of(900m), categoryId, new DateTime(2026, 4, 10)));

        var result = context.Budget.GetSummary(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Equal(100m, result.Value!.Expenses.Value);
        Assert.Equal(1, result.Value.TransactionCount);
    }

    [Fact]
    public void Porownanie_planu_z_wykonaniem_pokazuje_odchylenia()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categories = context.Categories.GetByKind(CategoryKind.Expense).Value!.ToList();
        var first = categories[0];
        var second = categories[1];

        var plan = new BudgetPlan("2026-03");
        plan.AddItem(new BudgetPlanItem(0, first.Id, Money.Of(1000m)));
        plan.AddItem(new BudgetPlanItem(0, second.Id, Money.Of(300m)));
        Assert.True(context.Plans.Insert(plan).Success);

        context.Transactions.Insert(new Expense(Money.Of(800m), first.Id, new DateTime(2026, 3, 10)));
        context.Transactions.Insert(new Expense(Money.Of(500m), second.Id, new DateTime(2026, 3, 11)));

        var result = context.Budget.GetPlanComparison("2026-03");

        Assert.True(result.Success);
        Assert.Equal(2, result.Value!.Count);

        var firstRow = result.Value.Single(row => row.CategoryId == first.Id);
        Assert.Equal(first.Name, firstRow.CategoryName);
        Assert.Equal(1000m, firstRow.Planned.Value);
        Assert.Equal(800m, firstRow.Actual.Value);
        Assert.Equal(200m, firstRow.Difference.Value);
        Assert.False(firstRow.IsExceeded);

        var secondRow = result.Value.Single(row => row.CategoryId == second.Id);
        Assert.Equal(300m, secondRow.Planned.Value);
        Assert.Equal(500m, secondRow.Actual.Value);
        Assert.Equal(-200m, secondRow.Difference.Value);
        Assert.True(secondRow.IsExceeded);
    }

    [Fact]
    public void Brak_planu_nie_jest_błędem_i_pokazuje_same_przekroczenia()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var category = context.Categories.GetByKind(CategoryKind.Expense).Value!.First();

        context.Transactions.Insert(new Expense(Money.Of(450m), category.Id, new DateTime(2026, 3, 10)));

        var result = context.Budget.GetPlanComparison("2026-03");

        Assert.True(result.Success);
        var row = Assert.Single(result.Value!);
        Assert.Equal(0m, row.Planned.Value);
        Assert.Equal(450m, row.Actual.Value);
        Assert.True(row.IsExceeded);
    }

    [Fact]
    public void Plan_bez_wydatkow_pokazuje_zero_wykonania()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var category = context.Categories.GetByKind(CategoryKind.Expense).Value!.First();

        var plan = new BudgetPlan("2026-05");
        plan.AddItem(new BudgetPlanItem(0, category.Id, Money.Of(600m)));
        Assert.True(context.Plans.Insert(plan).Success);

        var result = context.Budget.GetPlanComparison("2026-05");

        Assert.True(result.Success);
        var row = Assert.Single(result.Value!);
        Assert.Equal(600m, row.Planned.Value);
        Assert.Equal(0m, row.Actual.Value);
        Assert.False(row.IsExceeded);
    }

    [Fact]
    public void Pusty_klucz_miesiaca_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.Budget.GetPlanComparison("  ");

        Assert.False(result.Success);
        Assert.Contains("pusty", result.ErrorMessage);
    }

    [Fact]
    public void Niepoprawny_klucz_miesiaca_kończy_sie_błędem()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.Budget.GetPlanComparison("2026-13");

        Assert.False(result.Success);
        Assert.Contains("RRRR-MM", result.ErrorMessage);
    }
}
