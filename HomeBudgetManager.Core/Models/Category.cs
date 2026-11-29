namespace HomeBudgetManager.Core.Models;

/// <summary>Rodzaj kategorii.</summary>
public enum CategoryKind
{
    /// <summary>Kategoria wydatków.</summary>
    Expense,

    /// <summary>Kategoria przychodów.</summary>
    Income
}

/// <summary>
/// Wspólna baza kategorii. Klasa abstrakcyjna — wydatki i przychody mają osobne,
/// dziedziczące typy (<see cref="ExpenseCategory"/>, <see cref="IncomeCategory"/>).
/// </summary>
public abstract class Category
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    protected Category()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    protected Category(string name, int? parentId = null, string? color = null)
    {
        Name = name;
        ParentId = parentId;
        Color = color;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Nazwa kategorii.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Identyfikator kategorii nadrzędnej (podkategorii).</summary>
    public int? ParentId { get; set; }

    /// <summary>Kolor kategorii w interfejsie (np. <c>#1F6FEB</c>).</summary>
    public string? Color { get; set; }

    /// <summary>Czy kategoria została zarchiwizowana (ukryta, ale zachowana w historii).</summary>
    public bool IsArchived { get; set; }

    /// <summary>Rodzaj kategorii.</summary>
    public abstract CategoryKind Kind { get; }

    /// <inheritdoc />
    public override string ToString() => Name;
}
