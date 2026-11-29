namespace HomeBudgetManager.Core.Models;

/// <summary>
/// Cel oszczędnościowy — np. „Nowy laptop — 40 000 zł”.
/// Stan zgromadzony zmienia się wyłącznie przez <see cref="Apply"/>.
/// </summary>
public sealed class SavingsGoal
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public SavingsGoal()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    /// <exception cref="ArgumentException">Gdy kwota docelowa nie jest dodatnia.</exception>
    public SavingsGoal(string name, Money targetAmount, DateTime? deadline = null, int? walletId = null)
    {
        ArgumentNullException.ThrowIfNull(targetAmount);
        if (targetAmount.Value <= 0m)
        {
            throw new ArgumentException("Kwota docelowa musi być większa od zera.", nameof(targetAmount));
        }

        Name = name;
        TargetAmount = targetAmount;
        Deadline = deadline?.Date;
        WalletId = walletId;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Nazwa celu.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Kwota docelowa.</summary>
    public Money TargetAmount { get; set; } = Money.Zero;

    /// <summary>Kwota już zgromadzona.</summary>
    public Money CurrentAmount { get; set; } = Money.Zero;

    /// <summary>Opcjonalny termin realizacji celu.</summary>
    public DateTime? Deadline { get; set; }

    /// <summary>Czy cel ma wyznaczony termin realizacji.</summary>
    public bool HasDeadline => Deadline.HasValue;

    /// <summary>Opcjonalny portfel, z którego pochodzą wpłaty.</summary>
    public int? WalletId { get; set; }

    /// <summary>Czy cel został osiągnięty.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Procent realizacji celu (0–100).</summary>
    public decimal ProgressPercent => TargetAmount.Value <= 0m
        ? 0m
        : Math.Round(Math.Min(100m, CurrentAmount.Value / TargetAmount.Value * 100m), 2);

    /// <summary>Kwota pozostała do zebrania (może być ujemna przy nadwyżce).</summary>
    public Money Remaining => TargetAmount.Minus(CurrentAmount);

    /// <summary>
    /// Dodaje wpłatę do celu i aktualizuje status realizacji.
    /// </summary>
    /// <exception cref="ArgumentException">Gdy wpłata nie jest dodatnia.</exception>
    /// <exception cref="InvalidOperationException">
    /// Gdy saldo po wpłacie przekroczyłoby podwójność kwoty docelowej.
    /// </exception>
    public void Apply(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (amount.Value <= 0m)
        {
            throw new ArgumentException("Wpłata musi być większa od zera.", nameof(amount));
        }

        var updated = CurrentAmount.Plus(amount);
        if (TargetAmount.Value > 0m && updated.Value > TargetAmount.Value * 2m)
        {
            throw new InvalidOperationException("Saldo celu nie może przekroczyć podwójności kwoty docelowej.");
        }

        CurrentAmount = updated;
        if (TargetAmount.Value > 0m && CurrentAmount.Value >= TargetAmount.Value)
        {
            IsCompleted = true;
        }
    }

    /// <inheritdoc />
    public override string ToString() => $"{Name}: {CurrentAmount} / {TargetAmount} ({ProgressPercent}%)";
}
