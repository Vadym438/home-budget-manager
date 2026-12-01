using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa budżetu: podsumowanie przychodów i wydatków za okres oraz
/// porównanie planu miesięcznego z faktycznym wykonaniem.
/// Usługa nie wykonuje zapytań SQL — operuje wyłącznie na repozytoriach.
/// </summary>
public sealed class BudgetService
{
    private readonly TransactionRepository _transactions;
    private readonly CategoryRepository _categories;
    private readonly BudgetPlanRepository _plans;

    /// <summary>Tworzy usługę budżetu na podstawie repozytoriów.</summary>
    public BudgetService(
        TransactionRepository transactions,
        CategoryRepository categories,
        BudgetPlanRepository plans)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(plans);

        _transactions = transactions;
        _categories = categories;
        _plans = plans;
    }

    /// <summary>Liczy przychody, wydatki i saldo za wskazany przedział czasowy.</summary>
    public OperationResult<BudgetSummary> GetSummary(Period period)
    {
        ArgumentNullException.ThrowIfNull(period);

        var result = _transactions.GetByPeriod(period);
        if (!result.Success)
        {
            return OperationResult<BudgetSummary>.Fail(result.DescribeError());
        }

        var items = result.Value ?? new List<Transaction>();
        var income = items
            .Where(item => item.Kind == TransactionKind.Income)
            .Sum(item => item.Amount.Value);
        var expenses = items
            .Where(item => item.Kind == TransactionKind.Expense)
            .Sum(item => item.Amount.Value);

        return OperationResult<BudgetSummary>.Ok(new BudgetSummary
        {
            Income = Money.Of(income),
            Expenses = Money.Of(expenses),
            TransactionCount = items.Count
        });
    }

    /// <summary>
    /// Porównuje plan budżetu na dany miesiąc z faktycznym wykonaniem.
    /// Brak planu nie jest błędem — wtedy wszystkie wydatki są traktowane
    /// jako przekroczenie zaplanowanej kwoty.
    /// </summary>
    /// <param name="month">Klucz miesiąca w formacie <c>RRRR-MM</c>.</param>
    public OperationResult<IReadOnlyList<CategorySummary>> GetPlanComparison(string month)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            return OperationResult<IReadOnlyList<CategorySummary>>.Fail("Klucz miesiąca nie może być pusty.");
        }

        Period period;
        try
        {
            period = Period.ForMonth(month);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return OperationResult<IReadOnlyList<CategorySummary>>.Fail("Klucz miesiąca musi mieć postać RRRR-MM.");
        }

        var categoriesResult = _categories.GetAll();
        if (!categoriesResult.Success)
        {
            return OperationResult<IReadOnlyList<CategorySummary>>.Fail(categoriesResult.DescribeError());
        }

        var names = categoriesResult.Value!.ToDictionary(category => category.Id, category => category.Name);

        var planResult = _plans.GetByMonth(month);
        if (!planResult.Success)
        {
            return OperationResult<IReadOnlyList<CategorySummary>>.Fail(planResult.DescribeError());
        }

        var planned = planResult.Value?.Items ?? (IReadOnlyList<BudgetPlanItem>)Array.Empty<BudgetPlanItem>();

        var transactionsResult = _transactions.GetByPeriod(period);
        if (!transactionsResult.Success)
        {
            return OperationResult<IReadOnlyList<CategorySummary>>.Fail(transactionsResult.DescribeError());
        }

        var actual = transactionsResult.Value!
            .Where(item => item.Kind == TransactionKind.Expense)
            .GroupBy(item => item.CategoryId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Amount.Value));

        var categoryIds = planned
            .Select(item => item.CategoryId)
            .Union(actual.Keys)
            .OrderBy(id => id)
            .ToList();

        var summaries = categoryIds
            .Select(categoryId => new CategorySummary
            {
                CategoryId = categoryId,
                CategoryName = names.TryGetValue(categoryId, out var name) ? name : $"Kategoria {categoryId}",
                Planned = Money.Of(planned
                    .Where(item => item.CategoryId == categoryId)
                    .Sum(item => item.PlannedAmount.Value)),
                Actual = Money.Of(actual.TryGetValue(categoryId, out var amount) ? amount : 0m)
            })
            .ToList();

        return OperationResult<IReadOnlyList<CategorySummary>>.Ok(summaries);
    }
}
