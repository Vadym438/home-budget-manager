using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Jedna usługa dla całej logiki biznesowej: podsumowanie budżetu, porównanie
/// planu z wykonaniem, zestawienia kategorii oraz cele oszczędnościowe z wpłatami.
/// Usługa nie wykonuje zapytań SQL — operuje wyłącznie na repozytorium.
/// </summary>
public sealed class BudgetService
{
    private readonly Repository _repository;

    /// <summary>Tworzy usługę na podstawie repozytorium.</summary>
    public BudgetService(Repository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    #region Budżet

    /// <summary>Liczy przychody, wydatki i saldo za wskazany przedział czasowy.</summary>
    public (Money Income, Money Expenses, Money Balance, int TransactionCount) GetSummary(DateTime from, DateTime to)
    {
        var transactions = _repository.GetTransactions(from, to);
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
        var (from, to) = Repository.MonthRange(DateTime.Parse($"{month}-01"));
        var names = _repository.GetCategories().ToDictionary(category => category.Id, category => category.Name);
        var planned = _repository.GetBudgetPlan(month);

        var actual = _repository.GetTransactions(from, to)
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
        DateTime from,
        DateTime to,
        TransactionKind kind)
    {
        var names = _repository.GetCategories().ToDictionary(category => category.Id, category => category.Name);

        var rows = _repository.GetTransactions(from, to)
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

    #endregion

    #region Cele oszczędnościowe

    /// <summary>Zestawienie stanu wszystkich celów oszczędnościowych.</summary>
    public IReadOnlyList<SavingsGoal> GetGoals() => _repository.GetGoals();

    /// <summary>
    /// Tworzy nowy cel oszczędnościowy.
    /// </summary>
    /// <param name="name">Nazwa celu — wymagana.</param>
    /// <param name="targetAmount">Kwota docelowa — musi być większa od zera.</param>
    /// <param name="deadline">Opcjonalny termin realizacji celu.</param>
    /// <exception cref="ArgumentException">Gdy nazwa lub kwota docelowa są nieprawidłowe.</exception>
    public SavingsGoal AddGoal(string? name, Money? targetAmount, DateTime? deadline)
    {
        var cleanName = (name ?? string.Empty).Trim();
        if (cleanName.Length == 0)
        {
            throw new ArgumentException("Nazwa celu jest wymagana.", nameof(name));
        }

        if (targetAmount is null)
        {
            throw new ArgumentException("Kwota docelowa jest wymagana.", nameof(targetAmount));
        }

        if (targetAmount.Value <= 0m)
        {
            throw new ArgumentException("Kwota docelowa musi być większa od zera.", nameof(targetAmount));
        }

        return _repository.AddGoal(new SavingsGoal(cleanName, targetAmount, deadline));
    }

    /// <summary>Aktualizuje nazwę, kwotę docelową i termin celu.</summary>
    public void UpdateGoal(SavingsGoal goal)
    {
        ArgumentNullException.ThrowIfNull(goal);

        var cleanName = goal.Name.Trim();
        if (cleanName.Length == 0)
        {
            throw new ArgumentException("Nazwa celu jest wymagana.", nameof(goal));
        }

        if (goal.TargetAmount.Value <= 0m)
        {
            throw new ArgumentException("Kwota docelowa musi być większa od zera.", nameof(goal));
        }

        goal.Name = cleanName;
        _repository.UpdateGoal(goal);
    }

    /// <summary>
    /// Zapisuje wpłatę na cel oszczędnościowy i zwraca zaktualizowany stan celu.
    /// </summary>
    /// <param name="goalId">Identyfikator celu.</param>
    /// <param name="amount">Kwota wpłaty — musi być większa od zera.</param>
    /// <param name="contributedOn">Data wpłaty.</param>
    /// <param name="note">Opcjonalna notatka.</param>
    /// <exception cref="ArgumentException">Gdy kwota wpłaty jest nieprawidłowa.</exception>
    public SavingsGoal AddContribution(int goalId, Money? amount, DateTime contributedOn, string? note)
    {
        if (goalId <= 0)
        {
            throw new ArgumentException("Nie wskazano celu oszczędnościowego.", nameof(goalId));
        }

        if (amount is null)
        {
            throw new ArgumentException("Kwota wpłaty jest wymagana.", nameof(amount));
        }

        if (amount.Value <= 0m)
        {
            throw new ArgumentException("Kwota wpłaty musi być większa od zera.", nameof(amount));
        }

        return _repository.AddContribution(new SavingsContribution(goalId, amount, contributedOn, note));
    }

    /// <summary>Historia wpłat na wskazany cel.</summary>
    public IReadOnlyList<SavingsContribution> GetContributions(int goalId) => _repository.GetContributions(goalId);

    /// <summary>Usuwa cel oszczędnościowy wraz z historią wpłat.</summary>
    public void DeleteGoal(int goalId) => _repository.DeleteGoal(goalId);

    #endregion
}
