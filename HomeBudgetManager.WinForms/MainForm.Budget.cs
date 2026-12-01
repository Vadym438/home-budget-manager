using System.Globalization;
using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Budżet” — planowane kwoty w kolumnie do edycji oraz faktycznie
/// poniesione wydatki w tym samym zestawieniu.
/// </summary>
public partial class MainForm
{
    private const int PlannedColumn = 1;

    private DataGridView _budgetGrid = null!;
    private DateTimePicker _budgetMonth = null!;
    private Label _budgetSummary = null!;

    /// <summary>Buduje zawartość zakładki „Budżet”.</summary>
    private void BuildBudgetTab()
    {
        _budgetGrid = CreateGrid();
        _budgetGrid.ReadOnly = false;
        _budgetGrid.Columns.Add("category", "Kategoria");
        _budgetGrid.Columns.Add("planned", "Planowana");
        _budgetGrid.Columns.Add("actual", "Wydano");
        _budgetGrid.Columns.Add("difference", "Różnica");
        _budgetGrid.Columns.Add("exceeded", "Przekroczono");
        _budgetGrid.Columns[0].Width = 220;
        _budgetGrid.Columns[1].Width = 130;
        _budgetGrid.Columns[2].Width = 130;
        _budgetGrid.Columns[3].Width = 130;
        _budgetGrid.Columns[4].Width = 110;
        _budgetGrid.Columns[0].ReadOnly = true;
        _budgetGrid.Columns[2].ReadOnly = true;
        _budgetGrid.Columns[3].ReadOnly = true;
        _budgetGrid.Columns[4].ReadOnly = true;

        _budgetMonth = CreateMonthPicker();
        _budgetMonth.Value = DateTime.Today;
        _budgetMonth.ValueChanged += (_, _) => Execute("Nie udało się odświeżyć planu", RefreshBudget);

        var toolbar = CreateToolbar();
        toolbar.Controls.Add(CreateLabel("Miesiąc:"));
        toolbar.Controls.Add(_budgetMonth);
        toolbar.Controls.Add(CreateButton("Zapisz plan", (_, _) => Execute("Nie udało się zapisać planu", SaveBudgetPlan)));
        toolbar.Controls.Add(CreateButton("Usuń plan", (_, _) => Execute("Nie udało się usunąć planu", DeleteBudgetPlan)));
        toolbar.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć planu", RefreshBudget)));

        _budgetSummary = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(4, 6, 4, 4)
        };

        var layout = CreateLayout(3);
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(_budgetGrid, 0, 1);
        layout.Controls.Add(_budgetSummary, 0, 2);

        _tabBudget.Controls.Add(layout);
    }

    /// <summary>Klucz miesiąca w formacie RRRR-MM.</summary>
    private string BudgetMonthKey => _budgetMonth.Value.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>Odświeża plan oraz porównanie z wykonaniem.</summary>
    private void RefreshBudget()
    {
        var monthKey = BudgetMonthKey;
        var planned = _repository.GetBudgetPlan(monthKey);
        var comparison = _budget.GetPlanComparison(monthKey);
        var actualByCategory = comparison.ToDictionary(row => row.CategoryId, row => row.Actual);

        _budgetGrid.Rows.Clear();
        foreach (var category in _repository.GetCategories().Where(item => item.Kind == CategoryKind.Expense))
        {
            var plan = planned.TryGetValue(category.Id, out var value) ? value : Money.Zero;
            var spent = actualByCategory.TryGetValue(category.Id, out var amount) ? amount : Money.Zero;

            var index = _budgetGrid.Rows.Add(
                category.Name,
                plan.Value.ToString("0.00", CultureInfo.InvariantCulture),
                UiFormatter.FormatMoney(spent),
                UiFormatter.FormatMoney(plan.Minus(spent)),
                spent.Value > plan.Value ? "TAK" : string.Empty);

            _budgetGrid.Rows[index].Tag = category.Id;
        }

        var totalPlanned = Money.Of(planned.Values.Sum(item => item.Value));
        var totalActual = Money.Of(comparison.Sum(row => row.Actual.Value));
        _budgetSummary.Text =
            $"Plan: {UiFormatter.FormatMoney(totalPlanned)}    " +
            $"Wydano: {UiFormatter.FormatMoney(totalActual)}    " +
            $"Różnica: {UiFormatter.FormatMoneySigned(totalPlanned.Minus(totalActual))}";
    }

    /// <summary>Zapisuje plan budżetu na wybrany miesiąc.</summary>
    private void SaveBudgetPlan()
    {
        var planned = new Dictionary<int, Money>();

        foreach (DataGridViewRow row in _budgetGrid.Rows)
        {
            if (row.Tag is not int categoryId)
            {
                continue;
            }

            var text = row.Cells[PlannedColumn].Value?.ToString() ?? string.Empty;
            if (!UiFormatter.TryParseAmount(text, out var amount) || amount <= 0m)
            {
                continue;
            }

            planned[categoryId] = Money.Of(amount);
        }

        _repository.SaveBudgetPlan(BudgetMonthKey, planned);
        RefreshBudget();
    }

    /// <summary>Usuwa plan budżetu na wybrany miesiąc.</summary>
    private void DeleteBudgetPlan()
    {
        var question = $"Czy na pewno usunąć plan budżetu na miesiąc {BudgetMonthKey}?";
        if (!Confirm(question, "Potwierdzenie usunięcia"))
        {
            return;
        }

        _repository.DeleteBudgetPlan(BudgetMonthKey);
        RefreshBudget();
    }
}
