using HomeBudgetManager.Core.Common;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Dane wpłaty przekazywane z okna wpłaty do widoku celów oszczędnościowych.
/// </summary>
public sealed class ContributionData
{
    /// <summary>Tworzy zestaw danych wpłaty.</summary>
    public ContributionData(decimal amount, DateTime contributedOn, string note)
    {
        Amount = amount;
        ContributedOn = contributedOn;
        Note = note;
    }

    /// <summary>Kwota wpłaty.</summary>
    public decimal Amount { get; set; }

    /// <summary>Data wpłaty.</summary>
    public DateTime ContributedOn { get; set; }

    /// <summary>Notatka do wpłaty.</summary>
    public string Note { get; set; } = string.Empty;
}
