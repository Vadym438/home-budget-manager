using HomeBudgetManager.Core.Common;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Okno rejestracji wpłaty na cel oszczędnościowy.
/// </summary>
public partial class AddContributionForm : Form
{
    private readonly AppServices _services;

    /// <summary>Tworzy okno wpłaty dla wskazanego celu.</summary>
    public AddContributionForm(AppServices services, int goalId)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        InitializeComponent();

        btnOk.Click += OnOk;
        dtpDate.Value = DateTime.Today;

        var goal = _services.Savings.GetGoal(goalId);
        lblGoalName.Text = goal.Success
            ? $"{goal.Value!.Name} ({UiFormatter.FormatMoney(goal.Value.Target)})"
            : "Nie znaleziono celu.";
    }

    /// <summary>Dane zatwierdzonej wpłaty — <c>null</c>, gdy użytkownik anulował.</summary>
    public ContributionData? Result { get; private set; }

    /// <summary>Obsługuje zatwierdzenie formularza.</summary>
    private void OnOk(object? sender, EventArgs e)
    {
        if (!UiFormatter.TryParseAmount(txtAmount.Text, out var amount) || amount <= 0m)
        {
            MessageBox.Show(
                this,
                "Kwota wpłaty musi być liczbą większą od zera.",
                "Niepoprawna kwota",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Result = new ContributionData(amount, dtpDate.Value.Date, txtNote.Text.Trim());

        DialogResult = DialogResult.OK;
        Close();
    }
}
