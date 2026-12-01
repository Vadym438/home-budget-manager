using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Widok celów oszczędnościowych: lista celów z postępem realizacji
/// oraz panel dodawania nowego celu.
/// </summary>
public partial class SavingsGoalView : UserControl
{
    private readonly AppServices _services;

    /// <summary>Tworzy widok celów oszczędnościowych.</summary>
    public SavingsGoalView(AppServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        InitializeComponent();

        BuildColumns();
    }

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RefreshData();
    }

    /// <summary>Tworzy kolumny tabeli celów.</summary>
    private void BuildColumns()
    {
        grid.Columns.Add("name", "Cel");
        grid.Columns.Add("target", "Docelowo");
        grid.Columns.Add("collected", "Zebrano");
        grid.Columns.Add("progress", "Postęp");
        grid.Columns.Add("missing", "Brakuje");
        grid.Columns.Add("deadline", "Termin");
        grid.Columns.Add("status", "Status");

        grid.Columns[0].Width = 220;
        grid.Columns[1].Width = 120;
        grid.Columns[2].Width = 120;
        grid.Columns[3].Width = 90;
        grid.Columns[4].Width = 120;
        grid.Columns[5].Width = 100;
        grid.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    /// <summary>Odświeża listę celów oszczędnościowych.</summary>
    public void RefreshData()
    {
        var goals = _services.Savings.GetGoals();
        if (!goals.Success)
        {
            grid.Rows.Clear();
            return;
        }

        grid.Rows.Clear();
        foreach (var goal in goals.Value!)
        {
            var status = goal.IsCompleted
                ? "Osiągnięty"
                : goal.IsDeadlineExceeded
                    ? "Termin minął"
                    : "W realizacji";

            var index = grid.Rows.Add(
                goal.Name,
                UiFormatter.FormatMoney(goal.Target),
                UiFormatter.FormatMoney(goal.Collected),
                UiFormatter.FormatPercentPrecise(goal.ProgressPercent),
                UiFormatter.FormatMoney(goal.Missing),
                goal.Missing.Value > 0m && goal.IsDeadlineExceeded
                    ? UiFormatter.FormatDate(DateTime.Today)
                    : string.Empty,
                status);

            grid.Rows[index].Tag = goal.GoalId;
        }
    }

    /// <summary>Wybrany cel z tabeli albo <c>null</c>.</summary>
    private int? SelectedGoalId()
        => grid.CurrentRow?.Tag is int goalId ? goalId : null;

    /// <summary>Włącza lub wyłącza pole terminu.</summary>
    private void OnTerminChanged(object? sender, EventArgs e) => dtpTermin.Enabled = chkTermin.Checked;

    /// <summary>Ustawia fokus na polu nazwy celu.</summary>
    private void OnNowyCel(object? sender, EventArgs e)
    {
        txtNazwa.Focus();
        txtNazwa.SelectAll();
    }

    /// <summary>Odświeża listę celów.</summary>
    private void OnOdswiez(object? sender, EventArgs e) => RefreshData();

    /// <summary>Dodaje nowy cel oszczędnościowy.</summary>
    private void OnDodajCel(object? sender, EventArgs e)
    {
        if (!UiFormatter.TryParseAmount(txtKwota.Text, out var amount) || amount <= 0m)
        {
            MessageBox.Show(
                this,
                "Kwota docelowa musi być liczbą większą od zera.",
                "Niepoprawna kwota",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DateTime? deadline = chkTermin.Checked ? dtpTermin.Value.Date : null;
        var result = _services.Savings.AddGoal(txtNazwa.Text, Money.Of(amount), deadline);

        if (!result.Success)
        {
            MessageBox.Show(
                this,
                result.DescribeError(),
                "Nie udało się dodać celu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        txtNazwa.Clear();
        txtKwota.Clear();
        RefreshData();
    }

    /// <summary>Rejestruje wpłatę na wybrany cel.</summary>
    private void OnWplac(object? sender, EventArgs e)
    {
        var goalId = SelectedGoalId();
        if (goalId is null)
        {
            MessageBox.Show(
                this,
                "Najpierw wybierz cel z listy.",
                "Brak zaznaczenia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new AddContributionForm(_services, goalId.Value);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return;
        }

        var data = dialog.Result;
        var result = _services.Savings.AddContribution(
            goalId.Value,
            Money.Of(data.Amount),
            data.ContributedOn,
            data.Note);

        if (!result.Success)
        {
            MessageBox.Show(
                this,
                result.DescribeError(),
                "Nie udało się zapisać wpłaty",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        RefreshData();
    }
}
