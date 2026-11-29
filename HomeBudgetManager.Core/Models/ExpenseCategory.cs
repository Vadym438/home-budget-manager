namespace HomeBudgetManager.Core.Models;

/// <summary>Kategoria wydatków (np. Mieszkanie, Jedzenie, Transport).</summary>
public sealed class ExpenseCategory : Category
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public ExpenseCategory()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    public ExpenseCategory(string name, int? parentId = null, string? color = null)
        : base(name, parentId, color)
    {
    }

    /// <inheritdoc />
    public override CategoryKind Kind => CategoryKind.Expense;
}
