namespace HomeBudgetManager.Core.Models;

/// <summary>Rodzaj portfela.</summary>
public enum WalletType
{
    /// <summary>Gotówka.</summary>
    Cash,

    /// <summary>Karta płatnicza.</summary>
    BankCard,

    /// <summary>Rachunek bankowy.</summary>
    BankAccount,

    /// <summary>Skarbonka / konto oszczędnościowe.</summary>
    Savings,

    /// <summary>Kredyt.</summary>
    Credit
}

/// <summary>
/// Portfel — zbiór środków, do którego przypisane są transakcje.
/// Saldo może być ujemne (np. przekroczenie limitu kredytowego).
/// </summary>
public sealed class Wallet
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public Wallet()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    public Wallet(string name, WalletType type = WalletType.Cash)
    {
        Name = name;
        Type = type;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Nazwa portfela.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Rodzaj portfela.</summary>
    public WalletType Type { get; set; } = WalletType.Cash;

    /// <summary>Bieżące saldo portfela.</summary>
    public Money Balance { get; set; } = Money.Zero;

    /// <summary>Aktualizuje saldo o podaną kwotę ze znakiem.</summary>
    public void Apply(Money amount, int sign)
    {
        ArgumentNullException.ThrowIfNull(amount);
        Balance = sign >= 0 ? Balance.Plus(amount) : Balance.Minus(amount);
    }

    /// <inheritdoc />
    public override string ToString() => $"{Name} ({Type}): {Balance}";
}
