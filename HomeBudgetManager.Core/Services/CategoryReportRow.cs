using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Wiersz raportu: jedna kategoria wraz z sumą kwot i udziałem w całości.
/// </summary>
public sealed class CategoryReportRow
{
    /// <summary>Identyfikator kategorii.</summary>
    public int CategoryId { get; set; }

    /// <summary>Nazwa kategorii.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Suma kwot w kategorii.</summary>
    public Money Amount { get; set; } = Money.Zero;

    /// <summary>Liczba operacji zsumowanych w kategorii.</summary>
    public int TransactionCount { get; set; }

    /// <summary>Udział kategorii w łącznej kwocie (0–100).</summary>
    public decimal SharePercent { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{CategoryName}: {Amount} ({SharePercent}%)";
}
