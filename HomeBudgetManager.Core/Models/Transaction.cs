namespace HomeBudgetManager.Core.Models;

/// <summary>Rodzaj transakcji finansowej.</summary>
public enum TransactionKind
{
    /// <summary>Wydatek — zmniejsza saldo portfela.</summary>
    Expense,

    /// <summary>Przychód — zwiększa saldo portfela.</summary>
    Income
}

/// <summary>
/// Wspólna baza wszystkich transakcji finansowych.
/// Klasa abstrakcyjna — konkretne typy (<see cref="Expense"/>, <see cref="Income"/>)
/// różnią się wpływem na saldo, co realizuje polimorfizm.
/// </summary>
public abstract class Transaction
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    protected Transaction()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    protected Transaction(Money amount, int categoryId, DateTime occurredOn, string? description = null, int? walletId = null)
    {
        ArgumentNullException.ThrowIfNull(amount);
        Amount = amount;
        CategoryId = categoryId;
        OccurredOn = occurredOn.Date;
        Description = description ?? string.Empty;
        WalletId = walletId;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Kwota transakcji.</summary>
    public Money Amount { get; set; } = Money.Zero;

    /// <summary>Identyfikator kategorii.</summary>
    public int CategoryId { get; set; }

    /// <summary>Identyfikator portfela (opcjonalny).</summary>
    public int? WalletId { get; set; }

    /// <summary>Data zaksięgowania operacji.</summary>
    public DateTime OccurredOn { get; set; }

    /// <summary>Krótki opis operacji.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Znak wpływu na saldo: <c>-1</c> dla wydatku, <c>1</c> dla przychodu.
    /// </summary>
    public abstract int Sign { get; }

    /// <summary>Rodzaj transakcji.</summary>
    public abstract TransactionKind Kind { get; }

    /// <summary>
    /// Aktualizuje saldo portfela. Metoda polimorficzna — wywołana przez referencję
    /// do typu bazowego, zachowuje się zgodnie z typem konkretnym obiektu.
    /// </summary>
    public abstract void ApplyTo(Wallet wallet);

    /// <summary>
    /// Odwraca wpływ transakcji na saldo portfela — używane przy poprawce
    /// oraz przy usuwaniu operacji.
    /// </summary>
    public abstract void RevertFrom(Wallet wallet);

    /// <summary>Kwota ze znakiem — ujemna dla wydatku, dodatnia dla przychodu.</summary>
    public decimal SignedValue => Sign * Amount.Value;

    /// <inheritdoc />
    public override string ToString() => $"{OccurredOn:yyyy-MM-dd} {Kind} {Amount}";
}
