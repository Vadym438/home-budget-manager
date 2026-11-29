namespace HomeBudgetManager.Core.Models;

/// <summary>Pozycja planu budżetu — kwota planowana dla jednej kategorii.</summary>
public sealed class BudgetPlanItem
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public BudgetPlanItem()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    public BudgetPlanItem(int planId, int categoryId, Money plannedAmount)
    {
        ArgumentNullException.ThrowIfNull(plannedAmount);
        if (plannedAmount.Value < 0m)
        {
            throw new ArgumentException("Kwota planowana nie może być ujemna.", nameof(plannedAmount));
        }

        PlanId = planId;
        CategoryId = categoryId;
        PlannedAmount = plannedAmount;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Identyfikator planu, do którego należy pozycja.</summary>
    public int PlanId { get; set; }

    /// <summary>Identyfikator kategorii.</summary>
    public int CategoryId { get; set; }

    /// <summary>Kwota planowana na kategorię.</summary>
    public Money PlannedAmount { get; set; } = Money.Zero;

    /// <inheritdoc />
    public override string ToString() => $"Kategoria {CategoryId}: {PlannedAmount}";
}
