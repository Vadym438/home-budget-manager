using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Operacje” — lista operacji finansowych wraz z podsumowaniem okresu.
/// Operację dodaje się i poprawia w polach formularza umieszczonych nad tabelą,
/// bez dodatkowych okien dialogowych.
/// </summary>
public partial class MainForm
{
    private DataGridView _operationsGrid = null!;
    private DateTimePicker _operationsMonth = null!;
    private Label _operationsSummary = null!;
    private ComboBox _operationsKind = null!;
    private ComboBox _operationsCategory = null!;
    private ComboBox _operationsWallet = null!;
    private readonly List<int> _operationsWalletIds = new();
    private TextBox _operationsAmount = null!;
    private TextBox _operationsDescription = null!;
    private DateTimePicker _operationsDate = null!;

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
        _operationsGrid.SelectionChanged += (_, _) => LoadSelectedOperation();

        _operationsMonth = CreateMonthPicker();
        _operationsMonth.Value = DateTime.Today;
        _operationsMonth.ValueChanged += (_, _) => Execute("Nie udało się odświeżyć listy", RefreshOperations);

        _operationsKind = CreateCombo(120);
        _operationsKind.Items.Add("Wydatek");
        _operationsKind.Items.Add("Przychód");
        _operationsKind.SelectedIndex = 0;
        _operationsKind.SelectedIndexChanged += (_, _) => FillOperationCategories();

        _operationsCategory = CreateCombo(180);
        _operationsWallet = CreateCombo(180);
        _operationsAmount = CreateTextBox(110);
        _operationsDescription = CreateTextBox(220);
        _operationsDate = CreateDatePicker();

        var form = CreateToolbar();
        form.Controls.Add(CreateLabel("Rodzaj:"));
        form.Controls.Add(_operationsKind);
        form.Controls.Add(CreateLabel("Kategoria:"));
        form.Controls.Add(_operationsCategory);
        form.Controls.Add(CreateLabel("Kwota:"));
        form.Controls.Add(_operationsAmount);
        form.Controls.Add(CreateLabel("Portfel:"));
        form.Controls.Add(_operationsWallet);
        form.Controls.Add(CreateLabel("Data:"));
        form.Controls.Add(_operationsDate);
        form.Controls.Add(CreateLabel("Opis:"));
        form.Controls.Add(_operationsDescription);

        var actions = CreateToolbar();
        actions.Controls.Add(CreateLabel("Miesiąc:"));
        actions.Controls.Add(_operationsMonth);
        actions.Controls.Add(CreateButton("Dodaj", (_, _) => Execute("Nie udało się dodać operacji", AddOperation)));
        actions.Controls.Add(CreateButton("Zaktualizuj", (_, _) => Execute("Nie udało się zapisać operacji", UpdateOperation)));
        actions.Controls.Add(CreateButton("Wyczyść", (_, _) => ClearOperationForm()));
        actions.Controls.Add(CreateButton("Usuń", (_, _) => Execute("Nie udało się usunąć operacji", DeleteOperation)));
        actions.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć listy", RefreshOperations)));

        _operationsSummary = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(4, 6, 4, 4)
        };

        var layout = CreateLayout(4);
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(_operationsGrid, 0, 2);
        layout.Controls.Add(_operationsSummary, 0, 3);

        _tabOperations.Controls.Add(layout);

        FillOperationCategories();
        FillOperationWallets();
    }

    /// <summary>Odświeża listę operacji oraz podsumowanie okresu.</summary>
    private void RefreshOperations()
    {
        var (from, to) = Repository.MonthRange(_operationsMonth.Value);

        // Lista portfeli musi być aktualna, zanim tabela wskaże wybraną operację —
        // inaczej wczytanie wiersza nie ustawi właściwego portfela.
        FillOperationWallets();

        var names = new Dictionary<int, string>();
        foreach (var category in _repository.GetCategories())
        {
            names[category.Id] = category.Name;
        }

        _operationsGrid.Rows.Clear();
        foreach (var transaction in _repository.GetTransactions(from, to))
        {
            var index = _operationsGrid.Rows.Add(
                UiFormatter.FormatDate(transaction.OccurredOn),
                UiFormatter.FormatTransactionKind(transaction.Kind),
                names.TryGetValue(transaction.CategoryId, out var name) ? name : $"Kategoria {transaction.CategoryId}",
                UiFormatter.FormatMoneySigned(transaction.Amount),
                transaction.Description);

            _operationsGrid.Rows[index].Tag = transaction;
        }

        var summary = _budget.GetSummary(from, to);
        _operationsSummary.Text =
            $"Przychody: {UiFormatter.FormatMoney(summary.Income)}    " +
            $"Wydatki: {UiFormatter.FormatMoney(summary.Expenses)}    " +
            $"Saldo: {UiFormatter.FormatMoneySigned(summary.Balance)}    " +
            $"Operacje: {summary.TransactionCount}";
    }

    /// <summary>Wczytuje do listy kategorie odpowiadające wybranemu rodzajowi operacji.</summary>
    private void FillOperationCategories()
    {
        var kind = _operationsKind.SelectedIndex == 1 ? CategoryKind.Income : CategoryKind.Expense;

        _operationsCategory.Items.Clear();
        foreach (var category in _repository.GetCategories().Where(item => item.Kind == kind))
        {
            _operationsCategory.Items.Add(category);
        }

        if (_operationsCategory.Items.Count > 0)
        {
            _operationsCategory.SelectedIndex = 0;
        }
    }

    /// <summary>Wczytuje do listy portfele — z uwzględnieniem zmian zapisanych w bazie.</summary>
    private void FillOperationWallets()
    {
        var selectedId = SelectedWalletId();

        _operationsWallet.Items.Clear();
        _operationsWalletIds.Clear();
        _operationsWallet.Items.Add("(bez portfela)");

        foreach (var wallet in _repository.GetWallets())
        {
            _operationsWallet.Items.Add($"{wallet.Name} ({UiFormatter.FormatWalletType(wallet.Type)})");
            _operationsWalletIds.Add(wallet.Id);
        }

        var index = selectedId.HasValue ? _operationsWalletIds.IndexOf(selectedId.Value) + 1 : 0;
        _operationsWallet.SelectedIndex = index > 0 && index < _operationsWallet.Items.Count ? index : 0;
    }

    /// <summary>Identyfikator wybranego portfela albo <c>null</c>, gdy wybrano „bez portfela”.</summary>
    private int? SelectedWalletId()
    {
        var index = _operationsWallet.SelectedIndex - 1;
        return index >= 0 && index < _operationsWalletIds.Count ? _operationsWalletIds[index] : null;
    }

    /// <summary>Wczytuje wybraną operację do formularza.</summary>
    private void LoadSelectedOperation()
    {
        var transaction = SelectedOperation();
        if (transaction is null)
        {
            return;
        }

        _operationsKind.SelectedIndex = transaction.Kind == TransactionKind.Income ? 1 : 0;
        FillOperationCategories();

        for (var index = 0; index < _operationsCategory.Items.Count; index++)
        {
            if (_operationsCategory.Items[index] is Category category && category.Id == transaction.CategoryId)
            {
                _operationsCategory.SelectedIndex = index;
                break;
            }
        }

        if (transaction.WalletId.HasValue)
        {
            var walletIndex = _operationsWalletIds.IndexOf(transaction.WalletId.Value);
            if (walletIndex >= 0)
            {
                _operationsWallet.SelectedIndex = walletIndex + 1;
            }
        }

        _operationsAmount.Text = transaction.Amount.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        _operationsDate.Value = transaction.OccurredOn;
        _operationsDescription.Text = transaction.Description;
    }

    /// <summary>Dodaje nową operację finansową.</summary>
    private void AddOperation()
    {
        _repository.AddTransaction(BuildOperation());
        ClearOperationForm();
        RefreshOperations();
    }

    /// <summary>Zapisuje zmiany wybranej operacji.</summary>
    private void UpdateOperation()
    {
        var selected = SelectedOperation();
        if (selected is null)
        {
            Warn("Najpierw wybierz operację z listy.");
            return;
        }

        var updated = BuildOperation();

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

        ClearOperationForm();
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
        ClearOperationForm();
        RefreshOperations();
    }

    /// <summary>Przygotowuje formularz do wpisania nowej operacji.</summary>
    private void ClearOperationForm()
    {
        _operationsAmount.Clear();
        _operationsDescription.Clear();
        _operationsDate.Value = DateTime.Today;
        _operationsKind.SelectedIndex = 0;
        FillOperationCategories();
        _operationsAmount.Focus();
    }

    /// <summary>Buduje operację na podstawie danych z formularza.</summary>
    private Transaction BuildOperation()
    {
        if (!UiFormatter.TryParseAmount(_operationsAmount.Text, out var amount) || amount <= 0m)
        {
            throw new ArgumentException("Kwota musi być liczbą większą od zera, np. 49,99.");
        }

        if (_operationsCategory.SelectedItem is not Category category)
        {
            throw new ArgumentException("Należy wybrać kategorię operacji.");
        }

        var kind = _operationsKind.SelectedIndex == 1 ? TransactionKind.Income : TransactionKind.Expense;
        var walletId = SelectedWalletId();

        return kind == TransactionKind.Income
            ? new Income(Money.Of(amount), category.Id, _operationsDate.Value.Date, _operationsDescription.Text.Trim(), walletId)
            : new Expense(Money.Of(amount), category.Id, _operationsDate.Value.Date, _operationsDescription.Text.Trim(), walletId);
    }

    /// <summary>Wybrana operacja z tabeli albo <c>null</c>.</summary>
    private Transaction? SelectedOperation() => _operationsGrid.CurrentRow?.Tag as Transaction;
}
