using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Core.Services;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Testy usługi raportów: zestawienia według kategorii oraz stanu celów.
/// </summary>
public class ReportServiceTests
{
    [Fact]
    public void Wydatki_sa_zsumowane_w_podziale_na_kategorie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categories = context.Categories.GetByKind(CategoryKind.Expense).Value!.ToList();
        var first = categories[0];
        var second = categories[1];

        context.Transactions.Insert(new Expense(Money.Of(500m), first.Id, new DateTime(2026, 3, 10)));
        context.Transactions.Insert(new Expense(Money.Of(300m), first.Id, new DateTime(2026, 3, 11)));
        context.Transactions.Insert(new Expense(Money.Of(200m), second.Id, new DateTime(2026, 3, 12)));

        var result = context.Report.GetExpensesByCategory(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Equal(2, result.Value!.Count);

        var firstRow = result.Value[0];
        Assert.Equal(first.Id, firstRow.CategoryId);
        Assert.Equal(first.Name, firstRow.CategoryName);
        Assert.Equal(800m, firstRow.Amount.Value);
        Assert.Equal(2, firstRow.TransactionCount);
        Assert.Equal(80m, firstRow.SharePercent);

        var secondRow = result.Value[1];
        Assert.Equal(200m, secondRow.Amount.Value);
        Assert.Equal(20m, secondRow.SharePercent);
    }

    [Fact]
    public void Wydatki_sa_posortowane_rosnaco_po_kwocie()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var categories = context.Categories.GetByKind(CategoryKind.Expense).Value!.ToList();

        context.Transactions.Insert(new Expense(Money.Of(100m), categories[0].Id, new DateTime(2026, 3, 10)));
        context.Transactions.Insert(new Expense(Money.Of(900m), categories[1].Id, new DateTime(2026, 3, 11)));

        var result = context.Report.GetExpensesByCategory(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Equal(900m, result.Value![0].Amount.Value);
        Assert.Equal(100m, result.Value[1].Amount.Value);
    }

    [Fact]
    public void Raport_wydatkow_pomija_przychody()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var expenseCategory = context.Categories.GetByKind(CategoryKind.Expense).Value!.First();
        var incomeCategory = context.Categories.GetByKind(CategoryKind.Income).Value!.First();

        context.Transactions.Insert(new Expense(Money.Of(500m), expenseCategory.Id, new DateTime(2026, 3, 10)));
        context.Transactions.Insert(new Income(Money.Of(3000m), incomeCategory.Id, new DateTime(2026, 3, 11)));

        var result = context.Report.GetExpensesByCategory(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        var row = Assert.Single(result.Value!);
        Assert.Equal(500m, row.Amount.Value);
        Assert.Equal(100m, row.SharePercent);
    }

    [Fact]
    public void Raport_przychodow_grupuje_po_kategoriach_przychodow()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var incomeCategory = context.Categories.GetByKind(CategoryKind.Income).Value!.First();

        context.Transactions.Insert(new Income(Money.Of(3000m), incomeCategory.Id, new DateTime(2026, 3, 10)));

        var result = context.Report.GetIncomesByCategory(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        var row = Assert.Single(result.Value!);
        Assert.Equal(incomeCategory.Name, row.CategoryName);
        Assert.Equal(3000m, row.Amount.Value);
        Assert.Equal(100m, row.SharePercent);
    }

    [Fact]
    public void Pusty_okres_daje_raport_bez_wierszy()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);

        var result = context.Report.GetExpensesByCategory(Period.ForMonth(2026, 3));

        Assert.True(result.Success);
        Assert.Empty(result.Value!);
    }

    [Fact]
    public void Stan_celow_w_raporcie_odzwierciedla_zapisy()
    {
        using var database = new TestDatabase();
        var context = new ServiceContext(database);
        var goal = new SavingsGoal("Nowy laptop", Money.Of(1000m));
        Assert.True(context.Goals.Insert(goal).Success);
        context.Savings.AddContribution(goal.Id, Money.Of(400m), new DateTime(2026, 3, 1));

        var result = context.Report.GetGoalsState();

        Assert.True(result.Success);
        var summary = Assert.Single(result.Value!);
        Assert.Equal("Nowy laptop", summary.Name);
        Assert.Equal(400m, summary.Collected.Value);
        Assert.Equal(40m, summary.ProgressPercent);
    }
}
