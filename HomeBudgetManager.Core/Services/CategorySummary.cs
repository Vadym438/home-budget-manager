using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Porównanie kwoty planowanej z faktycznie wykonaną dla jednej kategorii.
/// </summary>
public sealed class CategorySummary
{
    /// <summary>Identyfikator kategorii.</summary>
    public int CategoryId { get; set; }

    /// <summary>Nazwa kategorii.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Kwota zaplanowana w planie budżetu.</summary>
    public Money Planned { get; set; } = Money.Zero;

    /// <summary>Kwota faktycznie wydana.</summary>
    public Money Actual { get; set; } = Money.Zero;

    /// <summary>
    /// Różnica między planem a wykonaniem. Dodatnia oznacza,
    /// że wykonano mniej, niż zaplanowano.
    /// </summary>
    public Money Difference => Planned.Minus(Actual);

    /// <summary>Czy w kategorii przekroczono zaplanowaną kwotę.</summary>
    public bool IsExceeded => Actual.Value > Planned.Value;

    /// <inheritdoc />
    public override string ToString() => $"{CategoryName}: plan {Planned}, wykonanie {Actual}";
}
