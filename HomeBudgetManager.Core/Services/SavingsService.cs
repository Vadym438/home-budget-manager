using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa celów oszczędnościowych: zakładanie celów, obsługa wpłat
/// i zestawienie stanu zgromadzonych środków.
/// </summary>
public sealed class SavingsService
{
    private readonly Repository _repository;

    /// <summary>Tworzy usługę celów oszczędnościowych.</summary>
    public SavingsService(Repository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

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
}
