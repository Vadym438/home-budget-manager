using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Raporty” — wydatki i przychody w podziale na kategorie
/// oraz stan celów oszczędnościowych.
/// </summary>
public partial class MainForm
{
    private DateTimePicker _reportsMonth = null!;
    private DataGridView _reportsExpensesGrid = null!;
    private DataGridView _reportsIncomesGrid = null!;
    private DataGridView _reportsGoalsGrid = null!;

    /// <summary>Buduje zawartość zakładki „Raporty”.</summary>
    private void BuildReportsTab()
    {
        _reportsExpensesGrid = CreateGrid();
        BuildBreakdownColumns(_reportsExpensesGrid);

        _reportsIncomesGrid = CreateGrid();
        BuildBreakdownColumns(_reportsIncomesGrid);

        _reportsGoalsGrid = CreateGrid();
        _reportsGoalsGrid.Columns.Add("name", "Cel");
        _reportsGoalsGrid.Columns.Add("target", "Docelowo");
        _reportsGoalsGrid.Columns.Add("collected", "Zebrano");
        _reportsGoalsGrid.Columns.Add("progress", "Postęp");
        _reportsGoalsGrid.Columns.Add("status", "Status");
        _reportsGoalsGrid.Columns[0].Width = 200;
        _reportsGoalsGrid.Columns[1].Width = 110;
        _reportsGoalsGrid.Columns[2].Width = 110;
        _reportsGoalsGrid.Columns[3].Width = 90;
        _reportsGoalsGrid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        _reportsMonth = CreateMonthPicker();
        _reportsMonth.Value = DateTime.Today;
        _reportsMonth.ValueChanged += (_, _) => Execute("Nie udało się odświeżyć raportów", RefreshReports);

        var toolbar = CreateToolbar();
        toolbar.Controls.Add(CreateLabel("Miesiąc:"));
        toolbar.Controls.Add(_reportsMonth);
        toolbar.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć raportów", RefreshReports)));

        var breakdowns = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0)
        };

        breakdowns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        breakdowns.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        breakdowns.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        breakdowns.Controls.Add(_reportsExpensesGrid, 0, 0);
        breakdowns.Controls.Add(_reportsIncomesGrid, 0, 1);

        var columns = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };

        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        columns.Controls.Add(breakdowns, 0, 0);
        columns.Controls.Add(_reportsGoalsGrid, 1, 0);

        var layout = CreateLayout(2);
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(columns, 0, 1);

        _tabReports.Controls.Add(layout);
    }

    /// <summary>Tworzy kolumny tabeli zestawienia kategorii.</summary>
    private static void BuildBreakdownColumns(DataGridView grid)
    {
        grid.Columns.Add("category", "Kategoria");
        grid.Columns.Add("amount", "Kwota");
        grid.Columns.Add("share", "Udział");
        grid.Columns.Add("count", "Operacje");
        grid.Columns[0].Width = 200;
        grid.Columns[1].Width = 120;
        grid.Columns[2].Width = 90;
        grid.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    /// <summary>Odświeża wszystkie zestawienia raportu.</summary>
    private void RefreshReports()
    {
        var (from, to) = Repository.MonthRange(_reportsMonth.Value);

        FillBreakdown(_reportsExpensesGrid, _budget.GetCategoryBreakdown(from, to, TransactionKind.Expense));
        FillBreakdown(_reportsIncomesGrid, _budget.GetCategoryBreakdown(from, to, TransactionKind.Income));

        _reportsGoalsGrid.Rows.Clear();
        foreach (var goal in _budget.GetGoals())
        {
            var status = goal.IsCompleted
                ? "Osiągnięty"
                : goal.HasDeadline && goal.Deadline!.Value.Date < DateTime.Today
                    ? "Termin minął"
                    : "W realizacji";

            _reportsGoalsGrid.Rows.Add(
                goal.Name,
                UiFormatter.FormatMoney(goal.TargetAmount),
                UiFormatter.FormatMoney(goal.CurrentAmount),
                UiFormatter.FormatPercentPrecise(goal.ProgressPercent),
                status);
        }
    }

    /// <summary>Wypełnia tabelę zestawienia kategorii.</summary>
    private static void FillBreakdown(
        DataGridView grid,
        IReadOnlyList<(string CategoryName, Money Amount, int TransactionCount, decimal SharePercent)> rows)
    {
        grid.Rows.Clear();
        foreach (var row in rows)
        {
            grid.Rows.Add(
                row.CategoryName,
                UiFormatter.FormatMoney(row.Amount),
                UiFormatter.FormatPercentPrecise(row.SharePercent),
                row.TransactionCount);
        }
    }
}
