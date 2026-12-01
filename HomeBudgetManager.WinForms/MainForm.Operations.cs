using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>Zakładka „Operacje” — lista operacji finansowych wraz z podsumowaniem okresu.</summary>
public partial class MainForm
{
    private DataGridView _operationsGrid = null!;
    private DateTimePicker _operationsMonth = null!;
    private Label _operationsSummary = null!;
    private readonly Dictionary<int, string> _categoryNames = new();

    /// <summary>Buduje zawartość zakładki „Operacje”.</summary>
    private void BuildOperationsTab()
    {
        _operationsGrid = CreateGrid();
        _operationsGrid.Columns.Add("date", "Data");
        _operationsGrid.Columns.Add("kind", "Rodzaj");
        _operationsGrid.Columns.Add("category", "Kategoria");
        _operationsGrid.Columns.Add("amount", "Kwota");
        _operationsGrid.Columns.Add("description", "Opis");
        _operationsGrid.Columns[0].Width = 90;
        _operationsGrid.Columns[1].Width = 90;
        _operationsGrid.Columns[2].Width = 180;
        _operationsGrid.Columns[3].Width = 120;
        _operationsGrid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        _operationsMonth = CreateMonthPicker();
        _operationsMonth.Value = DateTime.Today;
        _operationsMonth.ValueChanged += (_, _) => Execute("Nie udało się odświeżyć listy", RefreshOperations);

        var toolbar = CreateToolbar();
        toolbar.Controls.Add(CreateLabel("Miesiąc:"));
        toolbar.Controls.Add(_operationsMonth);
        toolbar.Controls.Add(CreateButton("Dodaj", (_, _) => Execute("Nie udało się dodać operacji", AddOperation)));
        toolbar.Controls.Add(CreateButton("Edytuj", (_, _) => Execute("Nie udało się zapisać operacji", EditOperation)));
        toolbar.Controls.Add(CreateButton("Usuń", (_, _) => Execute("Nie udało się usunąć operacji", DeleteOperation)));
        toolbar.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć listy", RefreshOperations)));

        _operationsSummary = new Label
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
        layout.Controls.Add(_operationsGrid, 0, 1);
        layout.Controls.Add(_operationsSummary, 0, 2);

        _tabOperations.Controls.Add(layout);
    }

    /// <summary>Odświeża listę operacji oraz podsumowanie okresu.</summary>
    private void RefreshOperations()
    {
        var period = Period.ForMonth(_operationsMonth.Value.Year, _operationsMonth.Value.Month);

        _categoryNames.Clear();
        foreach (var category in _repository.GetCategories())
        {
            _categoryNames[category.Id] = category.Name;
        }

        _operationsGrid.Rows.Clear();
        foreach (var transaction in _repository.GetTransactions(period))
        {
            var index = _operationsGrid.Rows.Add(
                UiFormatter.FormatDate(transaction.OccurredOn),
                UiFormatter.FormatTransactionKind(transaction.Kind),
                CategoryName(transaction.CategoryId),
                UiFormatter.FormatMoneySigned(transaction.Amount),
                transaction.Description);

            _operationsGrid.Rows[index].Tag = transaction;
        }

        var summary = _budget.GetSummary(period);
        _operationsSummary.Text =
            $"Przychody: {UiFormatter.FormatMoney(summary.Income)}    " +
            $"Wydatki: {UiFormatter.FormatMoney(summary.Expenses)}    " +
            $"Saldo: {UiFormatter.FormatMoneySigned(summary.Balance)}    " +
            $"Operacje: {summary.TransactionCount}";
    }

    /// <summary>Dodaje nową operację finansową.</summary>
    private void AddOperation()
    {
        using var dialog = new TransactionDialog(_repository.GetCategories(), _repository.GetWallets());
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _repository.AddTransaction(BuildOperation(dialog));
        RefreshOperations();
    }

    /// <summary>Edytuje wybraną operację.</summary>
    private void EditOperation()
    {
        var selected = SelectedOperation();
        if (selected is null)
        {
            Warn("Najpierw wybierz operację z listy.");
            return;
        }

        using var dialog = new TransactionDialog(_repository.GetCategories(), _repository.GetWallets(), selected);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var updated = BuildOperation(dialog);

        // Rodzaj operacji jest ustalany raz — zmiana wymaga usunięcia starej
        // operacji i zapisania nowej, inaczej nie da się zmienić typu w bazie.
        if (updated.Kind != selected.Kind)
        {
            _repository.DeleteTransaction(selected.Id);
            _repository.AddTransaction(updated);
        }
        else
        {
            updated.Id = selected.Id;
            _repository.UpdateTransaction(updated);
        }

        RefreshOperations();
    }

    /// <summary>Usuwa wybraną operację.</summary>
    private void DeleteOperation()
    {
        var selected = SelectedOperation();
        if (selected is null)
        {
            Warn("Najpierw wybierz operację z listy.");
            return;
        }

        var question = $"Czy na pewno usunąć operację z {UiFormatter.FormatDate(selected.OccurredOn)} " +
                       $"na kwotę {UiFormatter.FormatMoney(selected.Amount)}?";
        if (!Confirm(question, "Potwierdzenie usunięcia"))
        {
            return;
        }

        _repository.DeleteTransaction(selected.Id);
        RefreshOperations();
    }

    /// <summary>Tworzy obiekt operacji na podstawie danych zatwierdzonych w oknie dialogowym.</summary>
    private static Transaction BuildOperation(TransactionDialog dialog)
        => dialog.Kind == TransactionKind.Income
            ? new Income(dialog.Amount, dialog.CategoryId, dialog.OccurredOn, dialog.Description, dialog.WalletId)
            : new Expense(dialog.Amount, dialog.CategoryId, dialog.OccurredOn, dialog.Description, dialog.WalletId);

    /// <summary>Wybrana operacja z tabeli albo <c>null</c>.</summary>
    private Transaction? SelectedOperation() => _operationsGrid.CurrentRow?.Tag as Transaction;

    /// <summary>Zwraca nazwę kategorii o podanym identyfikatorze.</summary>
    private string CategoryName(int categoryId)
        => _categoryNames.TryGetValue(categoryId, out var name) ? name : $"Kategoria {categoryId}";
}
