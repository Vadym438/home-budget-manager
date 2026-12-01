namespace HomeBudgetManager.Core.Models;

/// <summary>
/// Przychód — zwiększa saldo portfela.
/// Dziedziczy po <see cref="Transaction"/> i nadpisuje sposób aktualizacji salda.
/// </summary>
public sealed class Income : Transaction
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public Income()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    public Income(Money amount, int categoryId, DateTime occurredOn, string? description = null, int? walletId = null)
        : base(amount, categoryId, occurredOn, description, walletId)
    {
    }

    /// <inheritdoc />
    public override int Sign => 1;

    /// <inheritdoc />
    public override TransactionKind Kind => TransactionKind.Income;

    /// <inheritdoc />
    public override void ApplyTo(Wallet wallet)
    {
        ArgumentNullException.ThrowIfNull(wallet);
        wallet.Apply(Amount, Sign);
    }

    /// <inheritdoc />
    public override void RevertFrom(Wallet wallet)
    {
        ArgumentNullException.ThrowIfNull(wallet);
        wallet.Apply(Amount, -Sign);
    }
}
