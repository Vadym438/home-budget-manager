using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Widok listy operacji finansowych za wybrany miesiąc.
/// </summary>
public partial class TransactionListView : UserControl
{
    private readonly AppServices _services;
    private readonly Dictionary<int, string> _categoryNames = new();

    /// <summary>Tworzy widok listy operacji.</summary>
    public TransactionListView(AppServices services)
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

    /// <summary>Tworzy kolumny tabeli operacji.</summary>
    private void BuildColumns()
    {
        grid.Columns.Add("date", "Data");
        grid.Columns.Add("kind", "Rodzaj");
        grid.Columns.Add("category", "Kategoria");
        grid.Columns.Add("amount", "Kwota");
        grid.Columns.Add("description", "Opis");

        grid.Columns[0].Width = 90;
        grid.Columns[1].Width = 90;
        grid.Columns[2].Width = 160;
        grid.Columns[3].Width = 120;
        grid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    /// <summary>Odświeża listę operacji oraz podsumowanie okresu.</summary>
    public void RefreshData()
    {
        var period = Period.ForMonth(dtpMiesiac.Value.Year, dtpMiesiac.Value.Month);

        LoadCategoryNames();

        var transactions = _services.TransactionsService.GetByPeriod(period);
        if (!transactions.Success)
        {
            grid.Rows.Clear();
            lblSummary.Text = $"Błąd: {transactions.DescribeError()}";
            return;
        }

        grid.Rows.Clear();
        foreach (var transaction in transactions.Value!)
        {
            var index = grid.Rows.Add(
                UiFormatter.FormatDate(transaction.OccurredOn),
                UiFormatter.FormatTransactionKind(transaction.Kind),
                CategoryName(transaction.CategoryId),
                UiFormatter.FormatMoneySigned(transaction.Amount),
                transaction.Description);
            grid.Rows[index].Tag = transaction;
        }

        var summary = _services.Budget.GetSummary(period);
        lblSummary.Text = summary.Success
            ? $"Przychody: {UiFormatter.FormatMoney(summary.Value!.Income)}    " +
              $"Wydatki: {UiFormatter.FormatMoney(summary.Value.Expenses)}    " +
              $"Saldo: {UiFormatter.FormatMoneySigned(summary.Value.Balance)}    " +
              $"Operacje: {summary.Value.TransactionCount}"
            : "Nie udało się policzyć podsumowania okresu.";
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

    /// <summary>Zwraca nazwę kategorii o podanym identyfikatorze.</summary>
    private string CategoryName(int categoryId)
        => _categoryNames.TryGetValue(categoryId, out var name) ? name : $"Kategoria {categoryId}";

    /// <summary>Wybrana operacja z tabeli albo <c>null</c>.</summary>
    private Transaction? SelectedTransaction()
        => grid.CurrentRow?.Tag as Transaction;

    /// <summary>Obsługuje zmianę wybranego miesiąca.</summary>
    private void OnMiesiacChanged(object? sender, EventArgs e) => RefreshData();

    /// <summary>Obsługuje odświeżenie listy.</summary>
    private void OnOdswiez(object? sender, EventArgs e) => RefreshData();

    /// <summary>Dodaje nową operację.</summary>
    private void OnDodaj(object? sender, EventArgs e)
    {
        using var dialog = new EditTransactionForm(_services);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return;
        }

        var data = dialog.Result;
        var result = _services.TransactionsService.Add(
            data.Kind,
            data.Amount,
            data.CategoryId,
            data.OccurredOn,
            data.Description,
            data.WalletId);

        ShowResult(result.Success, result.DescribeError());
        RefreshData();
    }

    /// <summary>Edytuje wybraną operację.</summary>
    private void OnEdytuj(object? sender, EventArgs e)
    {
        var transaction = SelectedTransaction();
        if (transaction is null)
        {
            MessageBox.Show(
                this,
                "Najpierw wybierz operację z listy.",
                "Brak zaznaczenia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new EditTransactionForm(_services, TransactionEditorData.FromTransaction(transaction));
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return;
        }

        var data = dialog.Result;

        // Rodzaj operacji jest w encji ustalany raz — zmiana wymaga
        // usunięcia starej operacji i zapisania nowej.
        if (data.Kind != transaction.Kind)
        {
            var removal = _services.TransactionsService.Delete(transaction.Id);
            if (!removal.Success)
            {
                ShowResult(false, removal.DescribeError());
                return;
            }

            var added = _services.TransactionsService.Add(
                data.Kind,
                data.Amount,
                data.CategoryId,
                data.OccurredOn,
                data.Description,
                data.WalletId);

            ShowResult(added.Success, added.DescribeError());
            RefreshData();
            return;
        }

        transaction.Amount = Money.Of(data.Amount);
        transaction.CategoryId = data.CategoryId;
        transaction.WalletId = data.WalletId;
        transaction.OccurredOn = data.OccurredOn;
        transaction.Description = data.Description;

        var result = _services.TransactionsService.Update(transaction);
        ShowResult(result.Success, result.DescribeError());
        RefreshData();
    }

    /// <summary>Usuwa wybraną operację.</summary>
    private void OnUsun(object? sender, EventArgs e)
    {
        var transaction = SelectedTransaction();
        if (transaction is null)
        {
            MessageBox.Show(
                this,
                "Najpierw wybierz operację z listy.",
                "Brak zaznaczenia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var question = $"Czy na pewno usunąć operację z {UiFormatter.FormatDate(transaction.OccurredOn)} " +
                       $"na kwotę {UiFormatter.FormatMoney(transaction.Amount)}?";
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

        var result = _services.TransactionsService.Delete(transaction.Id);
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
            "Nie udało się zapisać zmian",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
