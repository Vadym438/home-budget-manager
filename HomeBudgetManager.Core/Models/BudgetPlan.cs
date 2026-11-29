namespace HomeBudgetManager.Core.Models;

/// <summary>
/// Plan budżetu na konkretny miesiąc — zestaw pozycji (kategoria ↔ kwota planowana).
/// Pozycje przechowywane są w kolekcji, do której nie można dodać elementu z zewnątrza.
/// </summary>
public sealed class BudgetPlan
{
    private readonly List<BudgetPlanItem> _items = new();

    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public BudgetPlan()
    {
    }

    /// <summary>Konstruktor z kluczem miesiąca.</summary>
    public BudgetPlan(string month) => Month = month;

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Miesiąc planu w formacie <c>RRRR-MM</c>.</summary>
    public string Month { get; set; } = string.Empty;

    /// <summary>Pozycje planu.</summary>
    public IReadOnlyList<BudgetPlanItem> Items => _items;

    /// <summary>Suma kwot planowanych w danym miesiącu.</summary>
    public Money TotalPlanned => Money.Of(_items.Sum(item => item.PlannedAmount.Value));

    /// <summary>Dodaje pozycję do planu.</summary>
    public void AddItem(BudgetPlanItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    /// <summary>Usuwa wszystkie pozycje z planu.</summary>
    public void ClearItems() => _items.Clear();

    /// <inheritdoc />
    public override string ToString() => $"{Month}: {TotalPlanned}";
}
