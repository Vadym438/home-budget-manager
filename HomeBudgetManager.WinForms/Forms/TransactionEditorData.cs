using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Dane przekazywane między widokiem listy operacji a oknem edycji.
/// </summary>
public sealed class TransactionEditorData
{
    /// <summary>Tworzy zestaw danych do edycji.</summary>
    public TransactionEditorData(
        TransactionKind kind,
        decimal amount,
        int categoryId,
        int? walletId,
        DateTime occurredOn,
        string description)
    {
        Kind = kind;
        Amount = amount;
        CategoryId = categoryId;
        WalletId = walletId;
        OccurredOn = occurredOn;
        Description = description;
    }

    /// <summary>Rodzaj operacji.</summary>
    public TransactionKind Kind { get; set; }

    /// <summary>Kwota operacji.</summary>
    public decimal Amount { get; set; }

    /// <summary>Identyfikator kategorii.</summary>
    public int CategoryId { get; set; }

    /// <summary>Identyfikator portfela — <c>null</c>, gdy operacja nie jest przypisana do rachunku.</summary>
    public int? WalletId { get; set; }

    /// <summary>Data operacji.</summary>
    public DateTime OccurredOn { get; set; }

    /// <summary>Opis operacji.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Tworzy dane na podstawie istniejącej operacji.</summary>
    public static TransactionEditorData FromTransaction(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        return new TransactionEditorData(
            transaction.Kind,
            transaction.Amount.Value,
            transaction.CategoryId,
            transaction.WalletId,
            transaction.OccurredOn,
            transaction.Description);
    }
}
