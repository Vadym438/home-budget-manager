using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Stan celu oszczędnościowego — zestaw danych gotowy do wyświetlenia
/// w tabeli lub na karcie postępu.
/// </summary>
public sealed class SavingsGoalSummary
{
    /// <summary>Identyfikator celu.</summary>
    public int GoalId { get; set; }

    /// <summary>Nazwa celu.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Kwota docelowa.</summary>
    public Money Target { get; set; } = Money.Zero;

    /// <summary>Kwota już zgromadzona.</summary>
    public Money Collected { get; set; } = Money.Zero;

    /// <summary>Kwota, której jeszcze brakuje.</summary>
    public Money Missing { get; set; } = Money.Zero;

    /// <summary>Procent realizacji celu (0–100).</summary>
    public decimal ProgressPercent { get; set; }

    /// <summary>Czy cel został osiągnięty.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Czy termin celu minął, a cel nie został osiągnięty.</summary>
    public bool IsDeadlineExceeded { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{Name}: {Collected} / {Target} ({ProgressPercent}%)";
}
