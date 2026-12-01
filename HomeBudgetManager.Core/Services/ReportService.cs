using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa raportów: zestawienia wydatków i przychodów według kategorii
/// oraz stanu celów oszczędnościowych.
/// </summary>
public sealed class ReportService
{
    private readonly TransactionRepository _transactions;
    private readonly CategoryRepository _categories;
    private readonly SavingsService _savings;

    /// <summary>Tworzy usługę raportów na podstawie repozytoriów i usługi celów.</summary>
    public ReportService(
        TransactionRepository transactions,
        CategoryRepository categories,
        SavingsService savings)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(savings);

        _transactions = transactions;
        _categories = categories;
        _savings = savings;
    }

    /// <summary>Zestawienie wydatków w podziale na kategorie za dany okres.</summary>
    public OperationResult<IReadOnlyList<CategoryReportRow>> GetExpensesByCategory(Period period)
        => BuildByCategory(period, TransactionKind.Expense, CategoryKind.Expense);

    /// <summary>Zestawienie przychodów w podziale na kategorie za dany okres.</summary>
    public OperationResult<IReadOnlyList<CategoryReportRow>> GetIncomesByCategory(Period period)
        => BuildByCategory(period, TransactionKind.Income, CategoryKind.Income);

    /// <summary>Stan wszystkich celów oszczędnościowych.</summary>
    public OperationResult<IReadOnlyList<SavingsGoalSummary>> GetGoalsState() => _savings.GetGoals();

    /// <summary>
    /// Buduje zestawienie operacji danego rodzaju w podziale na kategorie
    /// wraz z udziałem każdej kategorii w łącznej kwocie.
    /// </summary>
    private OperationResult<IReadOnlyList<CategoryReportRow>> BuildByCategory(
        Period period,
        TransactionKind transactionKind,
        CategoryKind categoryKind)
    {
        ArgumentNullException.ThrowIfNull(period);

        var transactionsResult = _transactions.GetByPeriod(period);
        if (!transactionsResult.Success)
        {
            return OperationResult<IReadOnlyList<CategoryReportRow>>.Fail(transactionsResult.DescribeError());
        }

        var categoriesResult = _categories.GetByKind(categoryKind);
        if (!categoriesResult.Success)
        {
            return OperationResult<IReadOnlyList<CategoryReportRow>>.Fail(categoriesResult.DescribeError());
        }

        var names = categoriesResult.Value!.ToDictionary(category => category.Id, category => category.Name);

        var rows = transactionsResult.Value!
            .Where(item => item.Kind == transactionKind)
            .GroupBy(item => item.CategoryId)
            .Select(group => new CategoryReportRow
            {
                CategoryId = group.Key,
                CategoryName = names.TryGetValue(group.Key, out var name) ? name : $"Kategoria {group.Key}",
                Amount = Money.Of(group.Sum(item => item.Amount.Value)),
                TransactionCount = group.Count()
            })
            .OrderByDescending(row => row.Amount.Value)
            .ToList();

        var total = rows.Sum(row => row.Amount.Value);
        foreach (var row in rows)
        {
            row.SharePercent = total > 0m
                ? Math.Round(row.Amount.Value / total * 100m, 2)
                : 0m;
        }

        return OperationResult<IReadOnlyList<CategoryReportRow>>.Ok(rows);
    }
}
