namespace HomeBudgetManager.Core.Models;

/// <summary>Kategoria przychodów (np. Wynagrodzenie, Premia).</summary>
public sealed class IncomeCategory : Category
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public IncomeCategory()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    public IncomeCategory(string name, int? parentId = null, string? color = null)
        : base(name, parentId, color)
    {
    }

    /// <inheritdoc />
    public override CategoryKind Kind => CategoryKind.Income;
}
