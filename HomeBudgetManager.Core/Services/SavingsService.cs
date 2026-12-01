using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa celów oszczędnościowych: obsługa wpłat oraz zestawienia stanu celów.
/// Wpłata jest zapisywana przez repozytorium w jednej transakcji.
/// </summary>
public sealed class SavingsService
{
    private readonly SavingsGoalRepository _goals;
    private readonly ValidationService _validation;

    /// <summary>Tworzy usługę celów oszczędnościowych.</summary>
    public SavingsService(SavingsGoalRepository goals, ValidationService validation)
    {
        ArgumentNullException.ThrowIfNull(goals);
        ArgumentNullException.ThrowIfNull(validation);

        _goals = goals;
        _validation = validation;
    }

    /// <summary>
    /// Tworzy nowy cel oszczędnościowy.
    /// </summary>
    /// <param name="name">Nazwa celu — wymagana.</param>
    /// <param name="targetAmount">Kwota docelowa — musi być większa od zera.</param>
    /// <param name="deadline">Opcjonalny termin realizacji celu.</param>
    /// <param name="walletId">Opcjonalny portfel, z którego pochodzą wpłaty.</param>
    public OperationResult<SavingsGoal> AddGoal(
        string name,
        Money targetAmount,
        DateTime? deadline = null,
        int? walletId = null)
    {
        var nameResult = _validation.ValidateText(name, required: true, maxLength: 120);
        if (!nameResult.Success)
        {
            return nameResult.PropagateError<SavingsGoal>();
        }

        if (targetAmount is null)
        {
            return OperationResult<SavingsGoal>.Fail("Kwota docelowa jest wymagana.");
        }

        if (targetAmount.Value <= 0m)
        {
            return OperationResult<SavingsGoal>.Fail("Kwota docelowa musi być większa od zera.");
        }

        var goal = new SavingsGoal(nameResult.Value!, targetAmount, deadline, walletId);
        var result = _goals.Insert(goal);
        if (!result.Success)
        {
            return result.PropagateError<SavingsGoal>();
        }

        return OperationResult<SavingsGoal>.Ok(result.Value!);
    }

    /// <summary>
    /// Zapisuje wpłatę na cel oszczędnościowy i zwraca zaktualizowany stan celu.
    /// </summary>
    /// <param name="goalId">Identyfikator celu.</param>
    /// <param name="amount">Kwota wpłaty — musi być większa od zera.</param>
    /// <param name="contributedOn">Data wpłaty.</param>
    /// <param name="note">Opcjonalna notatka.</param>
    public OperationResult<SavingsGoal> AddContribution(
        int goalId,
        Money amount,
        DateTime contributedOn,
        string? note = null)
    {
        if (goalId <= 0)
        {
            return OperationResult<SavingsGoal>.Fail("Nie wskazano celu oszczędnościowego.");
        }

        if (amount is null)
        {
            return OperationResult<SavingsGoal>.Fail("Kwota wpłaty jest wymagana.");
        }

        if (amount.Value <= 0m)
        {
            return OperationResult<SavingsGoal>.Fail("Kwota wpłaty musi być większa od zera.");
        }

        var noteResult = _validation.ValidateText(note, required: false, maxLength: 500);
        if (!noteResult.Success)
        {
            return noteResult.PropagateError<SavingsGoal>();
        }

        var contribution = new SavingsContribution(goalId, amount, contributedOn, noteResult.Value);
        var result = _goals.AddContribution(contribution);
        if (!result.Success)
        {
            return result.PropagateError<SavingsGoal>();
        }

        return OperationResult<SavingsGoal>.Ok(result.Value!);
    }

    /// <summary>Zestawienia stanu wszystkich celów oszczędnościowych.</summary>
    /// <param name="onlyActive">
    /// Gdy <c>true</c>, pomija cele już osiągnięte.
    /// </param>
    public OperationResult<IReadOnlyList<SavingsGoalSummary>> GetGoals(bool onlyActive = false)
    {
        var result = _goals.GetAll();
        if (!result.Success)
        {
            return result.PropagateError<IReadOnlyList<SavingsGoalSummary>>();
        }

        var summaries = result.Value!
            .Select(ToSummary)
            .Where(summary => !onlyActive || !summary.IsCompleted)
            .ToList();

        return OperationResult<IReadOnlyList<SavingsGoalSummary>>.Ok(summaries);
    }

    /// <summary>Zestawienie stanu pojedynczego celu oszczędnościowego.</summary>
    public OperationResult<SavingsGoalSummary> GetGoal(int goalId)
    {
        var result = _goals.GetById(goalId);
        if (!result.Success)
        {
            return result.PropagateError<SavingsGoalSummary>();
        }

        if (result.Value is null)
        {
            return OperationResult<SavingsGoalSummary>.Fail($"Nie znaleziono celu o identyfikatorze {goalId}.");
        }

        return OperationResult<SavingsGoalSummary>.Ok(ToSummary(result.Value));
    }

    /// <summary>Historia wpłat na wskazany cel.</summary>
    public OperationResult<IReadOnlyList<SavingsContribution>> GetContributions(int goalId)
    {
        var result = _goals.GetContributions(goalId);
        if (!result.Success)
        {
            return result.PropagateError<IReadOnlyList<SavingsContribution>>();
        }

        return OperationResult<IReadOnlyList<SavingsContribution>>.Ok(result.Value ?? new List<SavingsContribution>());
    }

    /// <summary>Buduje zestawienie stanu celu na podstawie encji.</summary>
    private static SavingsGoalSummary ToSummary(SavingsGoal goal) => new()
    {
        GoalId = goal.Id,
        Name = goal.Name,
        Target = goal.TargetAmount,
        Collected = goal.CurrentAmount,
        Missing = goal.TargetAmount.Minus(goal.CurrentAmount),
        ProgressPercent = goal.ProgressPercent,
        IsCompleted = goal.IsCompleted,
        IsDeadlineExceeded = goal.HasDeadline
            && goal.Deadline!.Value.Date < DateTime.Today
            && !goal.IsCompleted
    };
}
