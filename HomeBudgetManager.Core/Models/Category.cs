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
/// Kategoria operacji finansowych. Jedna klasa z podziałem na wydatki
/// i przychody — opisanym właściwością <see cref="Kind"/>.
/// </summary>
public sealed class Category
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public Category()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    public Category(string name, CategoryKind kind)
    {
        Name = name;
        Kind = kind;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Nazwa kategorii.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Rodzaj kategorii — wydatki albo przychody.</summary>
    public CategoryKind Kind { get; set; } = CategoryKind.Expense;

    /// <inheritdoc />
    public override string ToString() => Name;
}
