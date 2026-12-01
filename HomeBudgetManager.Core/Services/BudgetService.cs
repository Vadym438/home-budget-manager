using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa budżetu i raportów: podsumowanie przychodów i wydatków za okres,
/// porównanie planu miesięcznego z wykonaniem oraz zestawienie kategorii.
/// Usługa nie wykonuje zapytań SQL — operuje wyłącznie na repozytorium.
/// </summary>
public sealed class BudgetService
{
    private readonly Repository _repository;

    /// <summary>Tworzy usługę budżetu na podstawie repozytorium.</summary>
    public BudgetService(Repository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    /// <summary>Liczy przychody, wydatki i saldo za wskazany przedział czasowy.</summary>
    public (Money Income, Money Expenses, Money Balance, int TransactionCount) GetSummary(Period period)
    {
        ArgumentNullException.ThrowIfNull(period);

        var transactions = _repository.GetTransactions(period);
        var income = transactions
            .Where(item => item.Kind == TransactionKind.Income)
            .Sum(item => item.Amount.Value);
        var expenses = transactions
            .Where(item => item.Kind == TransactionKind.Expense)
            .Sum(item => item.Amount.Value);

        return (Money.Of(income), Money.Of(expenses), Money.Of(income - expenses), transactions.Count);
    }

    /// <summary>
    /// Porównuje plan budżetu na dany miesiąc z faktycznym wykonaniem.
    /// Brak planu nie jest błędem — wtedy wszystkie wydatki są traktowane
    /// jako przekroczenie zaplanowanej kwoty.
    /// </summary>
    /// <param name="month">Klucz miesiąca w formacie <c>RRRR-MM</c>.</param>
    public IReadOnlyList<(int CategoryId, string CategoryName, Money Planned, Money Actual)> GetPlanComparison(string month)
    {
        var period = Period.ForMonth(month);
        var names = _repository.GetCategories().ToDictionary(category => category.Id, category => category.Name);
        var planned = _repository.GetBudgetPlan(month);

        var actual = _repository.GetTransactions(period)
            .Where(item => item.Kind == TransactionKind.Expense)
            .GroupBy(item => item.CategoryId)
            .ToDictionary(
                group => group.Key,
                group => Money.Of(group.Sum(item => item.Amount.Value)));

        return planned.Keys
            .Union(actual.Keys)
            .OrderBy(id => id)
            .Select(categoryId => (
                CategoryId: categoryId,
                CategoryName: names.TryGetValue(categoryId, out var name) ? name : $"Kategoria {categoryId}",
                Planned: planned.TryGetValue(categoryId, out var plan) ? plan : Money.Zero,
                Actual: actual.TryGetValue(categoryId, out var spent) ? spent : Money.Zero))
            .ToList();
    }

    /// <summary>
    /// Zestawienie operacji danego rodzaju w podziale na kategorie wraz
    /// z udziałem każdej kategorii w łącznej kwocie.
    /// </summary>
    public IReadOnlyList<(string CategoryName, Money Amount, int TransactionCount, decimal SharePercent)> GetCategoryBreakdown(
        Period period,
        TransactionKind kind)
    {
        ArgumentNullException.ThrowIfNull(period);

        var names = _repository.GetCategories().ToDictionary(category => category.Id, category => category.Name);

        var rows = _repository.GetTransactions(period)
            .Where(item => item.Kind == kind)
            .GroupBy(item => item.CategoryId)
            .Select(group => (
                CategoryName: names.TryGetValue(group.Key, out var name) ? name : $"Kategoria {group.Key}",
                Amount: Money.Of(group.Sum(item => item.Amount.Value)),
                TransactionCount: group.Count(),
                SharePercent: 0m))
            .OrderByDescending(row => row.Amount.Value)
            .ToList();

        var total = rows.Sum(row => row.Amount.Value);

        return rows
            .Select(row => (
                row.CategoryName,
                row.Amount,
                row.TransactionCount,
                total > 0m ? Math.Round(row.Amount.Value / total * 100m, 2) : 0m))
            .ToList();
    }
}
