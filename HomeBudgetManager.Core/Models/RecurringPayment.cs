namespace HomeBudgetManager.Core.Models;

/// <summary>
/// Szablon cyklicznej płatności (np. czynsz najmu co pierwszego dnia miesiąca).
/// Umożliwia jednorazowe zatwierdzanie stałych wydatków zamiast wpisywania ich ręcznie.
/// </summary>
public sealed class RecurringPayment
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public RecurringPayment()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Gdy dzień miesiąca jest poza zakresem 1–31.</exception>
    public RecurringPayment(
        string name,
        Money amount,
        int categoryId,
        int dayOfMonth,
        DateTime startDate,
        int? walletId = null,
        string? description = null)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (dayOfMonth is < 1 or > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(dayOfMonth), dayOfMonth, "Dzień miesiąca musi mieścić się w zakresie 1–31.");
        }

        Name = name;
        Amount = amount;
        CategoryId = categoryId;
        DayOfMonth = dayOfMonth;
        StartDate = startDate.Date;
        WalletId = walletId;
        Description = description ?? string.Empty;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Nazwa płatności.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Kwota płatności.</summary>
    public Money Amount { get; set; } = Money.Zero;

    /// <summary>Identyfikator kategorii.</summary>
    public int CategoryId { get; set; }

    /// <summary>Opcjonalny portfel.</summary>
    public int? WalletId { get; set; }

    /// <summary>Dzień miesiąca, w którym płatność jest wykonywana (1–31).</summary>
    public int DayOfMonth { get; set; } = 1;

    /// <summary>Data rozpoczęcia cyklu.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Czy płatność jest aktywna.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Krótki opis płatności.</summary>
    public string Description { get; set; } = string.Empty;

    /// <inheritdoc />
    public override string ToString() => $"{Name} ({DayOfMonth} dnia miesiąca): {Amount}";
}
