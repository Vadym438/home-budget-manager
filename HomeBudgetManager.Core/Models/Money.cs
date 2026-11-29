namespace HomeBudgetManager.Core.Models;

/// <summary>
/// Niezmienny typ wartościowy reprezentujący kwotę pieniężną.
/// Kwoty przechowujemy jako <see cref="decimal"/>, aby uniknąć błędów zaokrągleń.
/// </summary>
public sealed class Money : IEquatable<Money>, IComparable<Money>
{
    private Money(decimal value) => Value = value;

    /// <summary>Wartość kwoty.</summary>
    public decimal Value { get; }

    /// <summary>Kwota zerowa.</summary>
    public static Money Zero { get; } = new(0m);

    /// <summary>Tworzy kwotę o dowolnej wartości (ujemna oznacza np. przekroczenie salda).</summary>
    public static Money Of(decimal value) => new(value);

    /// <summary>Tworzy kwotę ściśle dodatnią — używaną dla przychodów, wydatków i wpłat.</summary>
    public static Money Positive(decimal value)
    {
        if (value <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Kwota musi być większa od zera.");
        }

        return new(value);
    }

    /// <summary>Czy kwota jest równa zeru.</summary>
    public bool IsZero => Value == 0m;

    /// <summary>Czy kwota jest dodatnia.</summary>
    public bool IsPositive => Value > 0m;

    /// <summary>Dodaje kwoty.</summary>
    public Money Plus(Money other) => new(Value + other.Value);

    /// <summary>Odejmuje kwoty (wynik może być ujemny — oznacza przekroczenie salda).</summary>
    public Money Minus(Money other) => new(Value - other.Value);

    /// <summary>Mnoży kwotę przez współczynnik (np. procent).</summary>
    public Money Times(decimal factor) => new(Value * factor);

    /// <summary>Porównuje kwoty.</summary>
    public int CompareTo(Money? other) => Value.CompareTo(other?.Value ?? 0m);

    /// <summary>Sprawdza równość kwot.</summary>
    public bool Equals(Money? other) => other is not null && Value == other.Value;

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as Money);

    /// <inheritdoc />
    public override int GetHashCode() => Value.GetHashCode();

    /// <inheritdoc />
    public override string ToString() => Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Dodawanie kwot.</summary>
    public static Money operator +(Money left, Money right) => left.Plus(right);

    /// <summary>Odejmowanie kwot.</summary>
    public static Money operator -(Money left, Money right) => left.Minus(right);

    /// <summary>Porównanie równości.</summary>
    public static bool operator ==(Money? left, Money? right) => left?.Equals(right) ?? right is null;

    /// <summary>Porównanie nierówności.</summary>
    public static bool operator !=(Money? left, Money? right) => !(left == right);

    /// <summary>Porównanie większości.</summary>
    public static bool operator >(Money left, Money right) => left.Value > right.Value;

    /// <summary>Porównanie mniejszości.</summary>
    public static bool operator <(Money left, Money right) => left.Value < right.Value;

    /// <summary>Porównanie większości lub równości.</summary>
    public static bool operator >=(Money left, Money right) => left.Value >= right.Value;

    /// <summary>Porównanie mniejszości lub równości.</summary>
    public static bool operator <=(Money left, Money right) => left.Value <= right.Value;
}
