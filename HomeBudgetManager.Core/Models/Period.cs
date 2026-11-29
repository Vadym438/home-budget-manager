namespace HomeBudgetManager.Core.Models;

/// <summary>
/// Zamknięty przedział czasowy (daty włącznie). Używany do filtrowania operacji
/// oraz do budowy planu budżetu na konkretny miesiąc.
/// </summary>
public sealed class Period
{
    /// <summary>Tworzy przedział czasowy.</summary>
    /// <exception cref="ArgumentException">Gdy data końcowa jest wcześniejsza od początkowej.</exception>
    public Period(DateTime from, DateTime to)
    {
        if (to.Date < from.Date)
        {
            throw new ArgumentException("Data końcowa nie może być wcześniejsza od daty początkowej.", nameof(to));
        }

        From = from.Date;
        To = to.Date;
    }

    /// <summary>Pierwszy dzień przedziału.</summary>
    public DateTime From { get; }

    /// <summary>Ostatni dzień przedziału (włącznie).</summary>
    public DateTime To { get; }

    /// <summary>Klucz miesiąca w formacie <c>RRRR-MM</c>.</summary>
    public string MonthKey => From.ToString("yyyy-MM");

    /// <summary>Liczba dni w przedziale.</summary>
    public int DaysCount => (To - From).Days + 1;

    /// <summary>Tworzy przedział obejmujący cały miesiąc.</summary>
    public static Period ForMonth(int year, int month)
    {
        if (year is < 1 or > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(year), year, "Rok musi mieścić się w zakresie 1–9999.");
        }

        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), month, "Miesiąc musi mieścić się w zakresie 1–12.");
        }

        var first = new DateTime(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        return new Period(first, last);
    }

    /// <summary>Tworzy przedział obejmujący miesiąc na podstawie klucza <c>RRRR-MM</c>.</summary>
    /// <exception cref="FormatException">Gdy klucz miesiąca ma nieprawidłowy format.</exception>
    public static Period ForMonth(string monthKey)
    {
        if (string.IsNullOrWhiteSpace(monthKey))
        {
            throw new ArgumentException("Klucz miesiąca nie może być pusty.", nameof(monthKey));
        }

        var parts = monthKey.Split('-');
        if (parts.Length != 2
            || !int.TryParse(parts[0], out var year)
            || !int.TryParse(parts[1], out var month))
        {
            throw new FormatException("Klucz miesiąca musi mieć postać RRRR-MM.");
        }

        return ForMonth(year, month);
    }

    /// <summary>Sprawdza, czy data mieści się w przedziale.</summary>
    public bool Contains(DateTime date)
    {
        var day = date.Date;
        return day >= From && day <= To;
    }

    /// <inheritdoc />
    public override string ToString() => $"{From:yyyy-MM-dd} – {To:yyyy-MM-dd}";
}
