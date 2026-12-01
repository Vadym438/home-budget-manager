using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Widok planu budżetu: planowana kwota w kolumnie do edycji oraz
/// faktycznie poniesione wydatki w tym samym zestawieniu.
/// </summary>
public partial class BudgetView : UserControl
{
    private readonly AppServices _services;
    private readonly Dictionary<int, string> _categoryNames = new();

    /// <summary>Tworzy widok planu budżetu.</summary>
    public BudgetView(AppServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        InitializeComponent();

        BuildColumns();
        dtpMiesiac.Value = DateTime.Today;
    }

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RefreshData();
    }

    /// <summary>Tworzy kolumny tabeli planu.</summary>
    private void BuildColumns()
    {
        grid.Columns.Add("category", "Kategoria");
        grid.Columns.Add("planned", "Planowana");
        grid.Columns.Add("actual", "Wydano");
        grid.Columns.Add("difference", "Różnica");
        grid.Columns.Add("exceeded", "Przekroczono");

        grid.Columns[0].Width = 200;
        grid.Columns[1].Width = 130;
        grid.Columns[2].Width = 130;
        grid.Columns[3].Width = 130;
        grid.Columns[4].Width = 110;

        grid.Columns[2].ReadOnly = true;
        grid.Columns[3].ReadOnly = true;
        grid.Columns[4].ReadOnly = true;
    }

    /// <summary>Klucz miesiąca w formacie RRRR-MM.</summary>
    private string MonthKey => dtpMiesiac.Value.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Odświeża plan oraz porównanie z wykonaniem.</summary>
    public void RefreshData()
    {
        LoadCategoryNames();

        var categories = _services.CategoriesService.GetByKind(CategoryKind.Expense);
        var plan = _services.PlansService.GetByMonth(MonthKey);

        var plannedByCategory = new Dictionary<int, Money>();
        if (plan.Success && plan.Value is not null)
        {
            foreach (var item in plan.Value.Items)
            {
                plannedByCategory[item.CategoryId] = item.PlannedAmount;
            }
        }

        var comparison = _services.Budget.GetPlanComparison(MonthKey);
        var actualByCategory = new Dictionary<int, Money>();
        if (comparison.Success)
        {
            foreach (var row in comparison.Value!)
            {
                actualByCategory[row.CategoryId] = row.Actual;
            }
        }

        grid.Rows.Clear();
        if (categories.Success)
        {
            foreach (var category in categories.Value!)
            {
                var planned = plannedByCategory.TryGetValue(category.Id, out var amount) ? amount : Money.Zero;
                var actual = actualByCategory.TryGetValue(category.Id, out var spent) ? spent : Money.Zero;

                var index = grid.Rows.Add(
                    category.Name,
                    planned.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                    UiFormatter.FormatMoney(actual),
                    UiFormatter.FormatMoney(planned.Minus(actual)),
                    actual.Value > planned.Value ? "TAK" : string.Empty);

                grid.Rows[index].Tag = category.Id;
            }
        }

        var totalPlanned = Money.Of(plannedByCategory.Values.Sum(item => item.Value));
        var totalActual = Money.Of(actualByCategory.Values.Sum(item => item.Value));
        lblSummary.Text = $"Plan: {UiFormatter.FormatMoney(totalPlanned)}    " +
                          $"Wydano: {UiFormatter.FormatMoney(totalActual)}    " +
                          $"Różnica: {UiFormatter.FormatMoneySigned(totalPlanned.Minus(totalActual))}";
    }

    /// <summary>Wczytuje nazwy kategorii do wyszukiwania po identyfikatorze.</summary>
    private void LoadCategoryNames()
    {
        _categoryNames.Clear();

        var categories = _services.CategoriesService.GetAll();
        if (categories.Success)
        {
            foreach (var category in categories.Value!)
            {
                _categoryNames[category.Id] = category.Name;
            }
        }
    }

    /// <summary>Obsługuje zmianę wybranego miesiąca.</summary>
    private void OnMiesiacChanged(object? sender, EventArgs e) => RefreshData();

    /// <summary>Obsługuje odświeżenie zestawienia.</summary>
    private void OnOdswiez(object? sender, EventArgs e) => RefreshData();

    /// <summary>Zapisuje plan budżetu na wybrany miesiąc.</summary>
    private void OnZapisz(object? sender, EventArgs e)
    {
        var plan = new BudgetPlan(MonthKey);

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.Tag is not int categoryId)
            {
                continue;
            }

            if (!UiFormatter.TryParseAmount(row.Cells["planned"].Value?.ToString(), out var amount))
            {
                continue;
            }

            if (amount <= 0m)
            {
                continue;
            }

            plan.AddItem(new BudgetPlanItem(0, categoryId, Money.Of(amount)));
        }

        var result = _services.PlansService.Save(plan);
        ShowResult(result.Success, result.DescribeError());
        RefreshData();
    }

    /// <summary>Usuwa plan budżetu na wybrany miesiąc.</summary>
    private void OnUsun(object? sender, EventArgs e)
    {
        var question = $"Czy na pewno usunąć plan budżetu na miesiąc {MonthKey}?";
        var answer = MessageBox.Show(
            this,
            question,
            "Potwierdzenie usunięcia",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        var result = _services.PlansService.Delete(MonthKey);
        ShowResult(result.Success, result.DescribeError());
        RefreshData();
    }

    /// <summary>Pokazuje komunikat o wyniku operacji.</summary>
    private void ShowResult(bool success, string message)
    {
        if (success)
        {
            return;
        }

        MessageBox.Show(
            this,
            message,
            "Nie udało się zapisać planu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
