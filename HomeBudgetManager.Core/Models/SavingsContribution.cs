namespace HomeBudgetManager.Core.Models;

/// <summary>Jedna wpłata na cel oszczędnościowy.</summary>
public sealed class SavingsContribution
{
    /// <summary>Konstruktor bezargumentowy — używany przy mapowaniu wiersza z bazy.</summary>
    public SavingsContribution()
    {
    }

    /// <summary>Konstruktor z danymi biznesowymi.</summary>
    /// <exception cref="ArgumentException">Gdy kwota wpłaty nie jest dodatnia.</exception>
    public SavingsContribution(int goalId, Money amount, DateTime contributedOn, string? note = null)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (amount.Value <= 0m)
        {
            throw new ArgumentException("Wpłata musi być większa od zera.", nameof(amount));
        }

        GoalId = goalId;
        Amount = amount;
        ContributedOn = contributedOn.Date;
        Note = note ?? string.Empty;
    }

    /// <summary>Identyfikator w bazie danych.</summary>
    public int Id { get; set; }

    /// <summary>Identyfikator celu oszczędnościowego.</summary>
    public int GoalId { get; set; }

    /// <summary>Kwota wpłaty.</summary>
    public Money Amount { get; set; } = Money.Zero;

    /// <summary>Data wpłaty.</summary>
    public DateTime ContributedOn { get; set; }

    /// <summary>Dodatkowa notatka.</summary>
    public string Note { get; set; } = string.Empty;

    /// <inheritdoc />
    public override string ToString() => $"{ContributedOn:yyyy-MM-dd} {Amount}";
}
