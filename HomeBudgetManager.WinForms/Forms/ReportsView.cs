using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using HomeBudgetManager.Core.Services;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Widok raportów: wydatki i przychody w podziale na kategorie
/// oraz stan celów oszczędnościowych.
/// </summary>
public partial class ReportsView : UserControl
{
    private readonly AppServices _services;

    /// <summary>Tworzy widok raportów.</summary>
    public ReportsView(AppServices services)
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

    /// <summary>Tworzy kolumny tabel raportów.</summary>
    private void BuildColumns()
    {
        BuildCategoryColumns(gridWydatki);
        BuildCategoryColumns(gridPrzychody);

        gridCele.Columns.Add("name", "Cel");
        gridCele.Columns.Add("target", "Docelowo");
        gridCele.Columns.Add("collected", "Zebrano");
        gridCele.Columns.Add("progress", "Postęp");
        gridCele.Columns.Add("status", "Status");

        gridCele.Columns[0].Width = 220;
        gridCele.Columns[1].Width = 120;
        gridCele.Columns[2].Width = 120;
        gridCele.Columns[3].Width = 90;
        gridCele.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    /// <summary>Tworzy kolumny zestawienia kategorii.</summary>
    private static void BuildCategoryColumns(DataGridView grid)
    {
        grid.Columns.Add("category", "Kategoria");
        grid.Columns.Add("amount", "Kwota");
        grid.Columns.Add("share", "Udział");
        grid.Columns.Add("count", "Operacje");

        grid.Columns[0].Width = 240;
        grid.Columns[1].Width = 140;
        grid.Columns[2].Width = 100;
        grid.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    /// <summary>Odświeża wszystkie zestawienia raportu.</summary>
    public void RefreshData()
    {
        var period = Period.ForMonth(dtpMiesiac.Value.Year, dtpMiesiac.Value.Month);

        FillCategoryGrid(gridWydatki, _services.Report.GetExpensesByCategory(period));
        FillCategoryGrid(gridPrzychody, _services.Report.GetIncomesByCategory(period));
        FillGoalsGrid();
    }

    /// <summary>Wypełnia tabelę kategorii wynikami raportu.</summary>
    private static void FillCategoryGrid(DataGridView grid, OperationResult<IReadOnlyList<CategoryReportRow>> result)
    {
        grid.Rows.Clear();
        if (!result.Success)
        {
            return;
        }

        foreach (var row in result.Value!)
        {
            grid.Rows.Add(
                row.CategoryName,
                UiFormatter.FormatMoney(row.Amount),
                UiFormatter.FormatPercentPrecise(row.SharePercent),
                row.TransactionCount);
        }
    }

    /// <summary>Wypełnia tabelę stanu celów oszczędnościowych.</summary>
    private void FillGoalsGrid()
    {
        gridCele.Rows.Clear();

        var goals = _services.Report.GetGoalsState();
        if (!goals.Success)
        {
            return;
        }

        foreach (var goal in goals.Value!)
        {
            var status = goal.IsCompleted
                ? "Osiągnięty"
                : goal.IsDeadlineExceeded
                    ? "Termin minął"
                    : "W realizacji";

            gridCele.Rows.Add(
                goal.Name,
                UiFormatter.FormatMoney(goal.Target),
                UiFormatter.FormatMoney(goal.Collected),
                UiFormatter.FormatPercentPrecise(goal.ProgressPercent),
                status);
        }
    }

    /// <summary>Obsługuje zmianę wybranego miesiąca.</summary>
    private void OnMiesiacChanged(object? sender, EventArgs e) => RefreshData();

    /// <summary>Obsługuje odświeżenie raportów.</summary>
    private void OnOdswiez(object? sender, EventArgs e) => RefreshData();
}
