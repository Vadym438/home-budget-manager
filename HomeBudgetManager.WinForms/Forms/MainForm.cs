namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Główne okno aplikacji: nawigacja między sekcjami
/// „Operacje / Budżet / Oszczędności / Raporty / Kategorie".
/// </summary>
public partial class MainForm : Form
{
    private readonly AppServices _services;

    /// <summary>Tworzy okno główne i umieszcza widoki w zakładkach.</summary>
    public MainForm(AppServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        InitializeComponent();

        tabOperations.Controls.Add(new TransactionListView(services));
        tabBudget.Controls.Add(new BudgetView(services));
        tabSavings.Controls.Add(new SavingsGoalView(services));
        tabReports.Controls.Add(new ReportsView(services));
        tabCategories.Controls.Add(new CategoryView(services));
    }
}
