using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa planu budżetu: odczyt planu na miesiąc, zapis planu wraz z pozycjami
/// oraz jego usunięcie.
/// </summary>
public sealed class BudgetPlanService
{
    private readonly BudgetPlanRepository _plans;
    private readonly ValidationService _validation;

    /// <summary>Tworzy usługę planu budżetu.</summary>
    public BudgetPlanService(BudgetPlanRepository plans, ValidationService validation)
    {
        ArgumentNullException.ThrowIfNull(plans);
        ArgumentNullException.ThrowIfNull(validation);

        _plans = plans;
        _validation = validation;
    }

    /// <summary>Odczytuje plan budżetu na wskazany miesiąc wraz z pozycjami.</summary>
    public OperationResult<BudgetPlan?> GetByMonth(string month)
    {
        var monthResult = _validation.ValidateText(month, required: true, maxLength: 7);
        if (!monthResult.Success)
        {
            return monthResult.PropagateError<BudgetPlan?>();
        }

        return _plans.GetByMonth(monthResult.Value!);
    }

    /// <summary>Odczytuje wszystkie plany budżetu wraz z pozycjami.</summary>
    public OperationResult<IReadOnlyList<BudgetPlan>> GetAll() => _plans.GetAll();

    /// <summary>
    /// Zapisuje plan budżetu — nowy plan jest dodawany, istniejący aktualizowany
    /// wraz z uzgodnieniem pozycji.
    /// </summary>
    public OperationResult<BudgetPlan> Save(BudgetPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        var monthResult = _validation.ValidateText(plan.Month, required: true, maxLength: 7);
        if (!monthResult.Success)
        {
            return monthResult.PropagateError<BudgetPlan>();
        }

        plan.Month = monthResult.Value!;

        foreach (var item in plan.Items)
        {
            var categoryResult = _validation.ValidateCategoryId(item.CategoryId);
            if (!categoryResult.Success)
            {
                return categoryResult.PropagateError<BudgetPlan>();
            }

            var amountResult = _validation.ValidateAmount(item.PlannedAmount?.Value, allowZero: true);
            if (!amountResult.Success)
            {
                return amountResult.PropagateError<BudgetPlan>();
            }

            item.PlannedAmount = amountResult.Value!;
        }

        var result = plan.Id == 0 ? _plans.Insert(plan) : _plans.Update(plan);
        if (!result.Success)
        {
            return result.PropagateError<BudgetPlan>();
        }

        return OperationResult<BudgetPlan>.Ok(result.Value!);
    }

    /// <summary>Usuwa plan budżetu wraz z jego pozycjami.</summary>
    public OperationResult<bool> Delete(string month)
    {
        var planResult = _plans.GetByMonth(month);
        if (!planResult.Success)
        {
            return planResult.PropagateError<bool>();
        }

        if (planResult.Value is null)
        {
            return OperationResult<bool>.Fail($"Nie znaleziono planu na miesiąc {month}.");
        }

        var result = _plans.Delete(planResult.Value.Id);
        if (!result.Success)
        {
            return result.PropagateError<bool>();
        }

        return OperationResult<bool>.Ok(result.Value);
    }
}
