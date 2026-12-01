using System.Globalization;
using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Oszczędności” — lista celów z postępem realizacji,
/// formularz nowego celu oraz historia wpłat wybranego celu.
/// </summary>
public partial class MainForm
{
    private DataGridView _savingsGrid = null!;
    private DataGridView _savingsHistoryGrid = null!;
    private TextBox _savingsName = null!;
    private TextBox _savingsTarget = null!;
    private CheckBox _savingsDeadlineEnabled = null!;
    private DateTimePicker _savingsDeadline = null!;
    private int? _savingsEditingId;

    /// <summary>Buduje zawartość zakładki „Oszczędności”.</summary>
    private void BuildSavingsTab()
    {
        _savingsGrid = CreateGrid();
        _savingsGrid.Columns.Add("name", "Cel");
        _savingsGrid.Columns.Add("target", "Docelowo");
        _savingsGrid.Columns.Add("collected", "Zebrano");
        _savingsGrid.Columns.Add("progress", "Postęp");
        _savingsGrid.Columns.Add("missing", "Brakuje");
        _savingsGrid.Columns.Add("deadline", "Termin");
        _savingsGrid.Columns.Add("status", "Status");
        _savingsGrid.Columns[0].Width = 220;
        _savingsGrid.Columns[1].Width = 120;
        _savingsGrid.Columns[2].Width = 120;
        _savingsGrid.Columns[3].Width = 90;
        _savingsGrid.Columns[4].Width = 120;
        _savingsGrid.Columns[5].Width = 100;
        _savingsGrid.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _savingsGrid.SelectionChanged += (_, _) => RefreshContributionHistory();

        _savingsHistoryGrid = CreateGrid();
        _savingsHistoryGrid.Columns.Add("date", "Data wpłaty");
        _savingsHistoryGrid.Columns.Add("amount", "Kwota");
        _savingsHistoryGrid.Columns.Add("note", "Notatka");
        _savingsHistoryGrid.Columns[0].Width = 120;
        _savingsHistoryGrid.Columns[1].Width = 130;
        _savingsHistoryGrid.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        _savingsName = new TextBox { Width = 220, Margin = new Padding(3, 5, 12, 3) };
        _savingsTarget = new TextBox { Width = 110, Margin = new Padding(3, 5, 12, 3) };
        _savingsDeadlineEnabled = new CheckBox { Text = "Termin", AutoSize = true, Margin = new Padding(3, 7, 6, 3) };
        _savingsDeadline = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Enabled = false,
            Width = 120,
            Margin = new Padding(3, 4, 12, 3)
        };

        _savingsDeadlineEnabled.CheckedChanged += (_, _) => _savingsDeadline.Enabled = _savingsDeadlineEnabled.Checked;

        var form = CreateToolbar();
        form.Controls.Add(CreateLabel("Cel:"));
        form.Controls.Add(_savingsName);
        form.Controls.Add(CreateLabel("Kwota docelowa:"));
        form.Controls.Add(_savingsTarget);
        form.Controls.Add(_savingsDeadlineEnabled);
        form.Controls.Add(_savingsDeadline);

        var actions = CreateToolbar();
        actions.Controls.Add(CreateButton("Nowy", (_, _) => ClearGoalForm()));
        actions.Controls.Add(CreateButton("Zapisz", (_, _) => Execute("Nie udało się zapisać celu", SaveGoal)));
        actions.Controls.Add(CreateButton("Edytuj", (_, _) => Execute("Nie udało się wczytać celu", EditGoal)));
        actions.Controls.Add(CreateButton("Wpłata", (_, _) => Execute("Nie udało się zapisać wpłaty", Contribute)));
        actions.Controls.Add(CreateButton("Usuń", (_, _) => Execute("Nie udało się usunąć celu", DeleteGoal)));
        actions.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć listy", RefreshSavings)));

        var historyLabel = new Label
        {
            Text = "Historia wpłat wybranego celu",
            Dock = DockStyle.Fill,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 6, 0, 2)
        };

        var layout = CreateLayout(5);
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));
        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(_savingsGrid, 0, 2);
        layout.Controls.Add(historyLabel, 0, 3);
        layout.Controls.Add(_savingsHistoryGrid, 0, 4);

        _tabSavings.Controls.Add(layout);
    }

    /// <summary>Odświeża listę celów oszczędnościowych.</summary>
    private void RefreshSavings()
    {
        _savingsGrid.Rows.Clear();
        foreach (var goal in _savings.GetGoals())
        {
            var status = goal.IsCompleted
                ? "Osiągnięty"
                : goal.HasDeadline && goal.Deadline!.Value.Date < DateTime.Today
                    ? "Termin minął"
                    : "W realizacji";

            var index = _savingsGrid.Rows.Add(
                goal.Name,
                UiFormatter.FormatMoney(goal.TargetAmount),
                UiFormatter.FormatMoney(goal.CurrentAmount),
                UiFormatter.FormatPercentPrecise(goal.ProgressPercent),
                UiFormatter.FormatMoney(goal.Remaining),
                goal.HasDeadline ? UiFormatter.FormatDate(goal.Deadline!.Value) : string.Empty,
                status);

            _savingsGrid.Rows[index].Tag = goal;
        }

        RefreshContributionHistory();
    }

    /// <summary>Odświeża historię wpłat wybranego celu.</summary>
    private void RefreshContributionHistory()
    {
        _savingsHistoryGrid.Rows.Clear();

        var goal = SelectedGoal();
        if (goal is null)
        {
            return;
        }

        foreach (var contribution in _savings.GetContributions(goal.Id))
        {
            _savingsHistoryGrid.Rows.Add(
                UiFormatter.FormatDate(contribution.ContributedOn),
                UiFormatter.FormatMoney(contribution.Amount),
                contribution.Note);
        }
    }

    /// <summary>Zapisuje cel z formularza — nowy albo edytowany.</summary>
    private void SaveGoal()
    {
        if (!UiFormatter.TryParseAmount(_savingsTarget.Text, out var amount) || amount <= 0m)
        {
            Warn("Kwota docelowa musi być liczbą większą od zera.");
            return;
        }

        var deadline = _savingsDeadlineEnabled.Checked ? _savingsDeadline.Value.Date : (DateTime?)null;

        if (_savingsEditingId.HasValue)
        {
            var goal = _savings.GetGoals().FirstOrDefault(item => item.Id == _savingsEditingId.Value);
            if (goal is null)
            {
                Warn("Nie znaleziono celu do edycji.");
                return;
            }

            goal.Name = _savingsName.Text;
            goal.TargetAmount = Money.Of(amount);
            goal.Deadline = deadline;
            _savings.UpdateGoal(goal);
        }
        else
        {
            _savings.AddGoal(_savingsName.Text, Money.Of(amount), deadline);
        }

        ClearGoalForm();
        RefreshSavings();
    }

    /// <summary>Wczytuje wybrany cel do formularza.</summary>
    private void EditGoal()
    {
        var goal = SelectedGoal();
        if (goal is null)
        {
            Warn("Najpierw wybierz cel z listy.");
            return;
        }

        _savingsEditingId = goal.Id;
        _savingsName.Text = goal.Name;
        _savingsTarget.Text = goal.TargetAmount.Value.ToString("0.00", CultureInfo.InvariantCulture);
        _savingsDeadlineEnabled.Checked = goal.HasDeadline;
        if (goal.HasDeadline)
        {
            _savingsDeadline.Value = goal.Deadline!.Value;
        }
    }

    /// <summary>Przygotowuje formularz do wpisania nowego celu.</summary>
    private void ClearGoalForm()
    {
        _savingsEditingId = null;
        _savingsName.Clear();
        _savingsTarget.Clear();
        _savingsDeadlineEnabled.Checked = false;
        _savingsDeadline.Value = DateTime.Today;
        _savingsName.Focus();
    }

    /// <summary>Rejestruje wpłatę na wybrany cel.</summary>
    private void Contribute()
    {
        var goal = SelectedGoal();
        if (goal is null)
        {
            Warn("Najpierw wybierz cel z listy.");
            return;
        }

        using var dialog = new ContributionDialog(goal.Name, goal.TargetAmount);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _savings.AddContribution(goal.Id, Money.Of(dialog.Amount), dialog.ContributedOn, dialog.Note);
        RefreshSavings();
    }

    /// <summary>Usuwa wybrany cel oszczędnościowy.</summary>
    private void DeleteGoal()
    {
        var goal = SelectedGoal();
        if (goal is null)
        {
            Warn("Najpierw wybierz cel z listy.");
            return;
        }

        var question = $"Czy na pewno usunąć cel „{goal.Name}” razem z historią wpłat?";
        if (!Confirm(question, "Potwierdzenie usunięcia"))
        {
            return;
        }

        _savings.DeleteGoal(goal.Id);
        ClearGoalForm();
        RefreshSavings();
    }

    /// <summary>Wybrany cel z tabeli albo <c>null</c>.</summary>
    private SavingsGoal? SelectedGoal() => _savingsGrid.CurrentRow?.Tag as SavingsGoal;
}
