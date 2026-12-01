using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Okno dodawania lub edycji operacji finansowej.
/// Zatwierdzone dane udostępnia jako zwykłe właściwości — bez dodatkowej
/// klasy wymiany danych.
/// </summary>
public sealed class TransactionDialog : Form
{
    private readonly IReadOnlyList<Category> _categories;

    private readonly ComboBox _kind = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly ComboBox _wallet = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly TextBox _amount = new() { Dock = DockStyle.Fill };
    private readonly DateTimePicker _date = new() { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
    private readonly TextBox _description = new() { Dock = DockStyle.Fill };

    /// <summary>Tworzy okno dla nowej albo edytowanej operacji.</summary>
    public TransactionDialog(IReadOnlyList<Category> categories, IReadOnlyList<Wallet> wallets, Transaction? existing = null)
    {
        _categories = categories;

        Text = existing is null ? "Nowa operacja" : "Edycja operacji";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(470, 300);

        _kind.Items.Add("Wydatek");
        _kind.Items.Add("Przychód");
        _kind.SelectedIndex = 0;
        _kind.SelectedIndexChanged += (_, _) => FillCategories();

        FillCategories();
        FillWallets(wallets);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(12, 12, 12, 4)
        };

        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (var row = 0; row < 6; row++)
        {
            fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        fields.Controls.Add(CreateLabel("Rodzaj:"), 0, 0);
        fields.Controls.Add(_kind, 1, 0);
        fields.Controls.Add(CreateLabel("Kwota:"), 0, 1);
        fields.Controls.Add(_amount, 1, 1);
        fields.Controls.Add(CreateLabel("Kategoria:"), 0, 2);
        fields.Controls.Add(_category, 1, 2);
        fields.Controls.Add(CreateLabel("Portfel:"), 0, 3);
        fields.Controls.Add(_wallet, 1, 3);
        fields.Controls.Add(CreateLabel("Data:"), 0, 4);
        fields.Controls.Add(_date, 1, 4);
        fields.Controls.Add(CreateLabel("Opis:"), 0, 5);
        fields.Controls.Add(_description, 1, 5);

        var ok = new Button { Text = "Zapisz", AutoSize = true, Margin = new Padding(6) };
        ok.Click += OnAccept;

        var cancel = new Button { Text = "Anuluj", AutoSize = true, DialogResult = DialogResult.Cancel, Margin = new Padding(6) };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Padding = new Padding(0, 4, 0, 0)
        };

        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(buttons, 0, 1);

        Controls.Add(layout);
        AcceptButton = ok;
        CancelButton = cancel;

        if (existing is not null)
        {
            Apply(existing);
        }
    }

    /// <summary>Rodzaj zatwierdzonej operacji.</summary>
    public TransactionKind Kind { get; private set; } = TransactionKind.Expense;

    /// <summary>Kwota zatwierdzonej operacji.</summary>
    public Money Amount { get; private set; } = Money.Zero;

    /// <summary>Identyfikator wybranej kategorii.</summary>
    public int CategoryId { get; private set; }

    /// <summary>Identyfikator wybranego portfela albo <c>null</c>.</summary>
    public int? WalletId { get; private set; }

    /// <summary>Data zatwierdzonej operacji.</summary>
    public DateTime OccurredOn { get; private set; } = DateTime.Today;

    /// <summary>Opis zatwierdzonej operacji.</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Wczytuje do listy kategorie odpowiadające wybranemu rodzajowi operacji.</summary>
    private void FillCategories()
    {
        var categoryKind = SelectedKind == TransactionKind.Income ? CategoryKind.Income : CategoryKind.Expense;

        _category.Items.Clear();
        foreach (var category in _categories.Where(item => item.Kind == categoryKind))
        {
            _category.Items.Add(category);
        }

        if (_category.Items.Count > 0)
        {
            _category.SelectedIndex = 0;
        }
    }

    /// <summary>Wczytuje do listy portfele.</summary>
    private void FillWallets(IReadOnlyList<Wallet> wallets)
    {
        _wallet.Items.Clear();
        _wallet.Items.Add("(bez portfela)");

        foreach (var wallet in wallets)
        {
            _wallet.Items.Add(wallet);
        }

        _wallet.SelectedIndex = 0;
    }

    /// <summary>Wybrany rodzaj operacji.</summary>
    private TransactionKind SelectedKind => _kind.SelectedIndex == 1 ? TransactionKind.Income : TransactionKind.Expense;

    /// <summary>Wybrany identyfikator portfela albo <c>null</c>.</summary>
    private int? SelectedWalletId
        => _wallet.SelectedIndex > 0 && _wallet.SelectedItem is Wallet wallet ? wallet.Id : null;

    /// <summary>Wprowadza dane istniejącej operacji do formularza.</summary>
    private void Apply(Transaction existing)
    {
        _kind.SelectedIndex = existing.Kind == TransactionKind.Income ? 1 : 0;

        for (var index = 0; index < _category.Items.Count; index++)
        {
            if (_category.Items[index] is Category category && category.Id == existing.CategoryId)
            {
                _category.SelectedIndex = index;
                break;
            }
        }

        for (var index = 1; index < _wallet.Items.Count; index++)
        {
            if (_wallet.Items[index] is Wallet wallet && wallet.Id == existing.WalletId)
            {
                _wallet.SelectedIndex = index;
                break;
            }
        }

        _amount.Text = existing.Amount.Value.ToString("0.00", CultureInfo.InvariantCulture);
        _date.Value = existing.OccurredOn;
        _description.Text = existing.Description;
    }

    /// <summary>Obsługuje zatwierdzenie formularza.</summary>
    private void OnAccept(object? sender, EventArgs e)
    {
        if (!UiFormatter.TryParseAmount(_amount.Text, out var amount) || amount <= 0m)
        {
            MessageBox.Show(
                this,
                "Kwota musi być liczbą większą od zera, np. 49,99.",
                "Niepoprawna kwota",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (_category.SelectedItem is not Category category)
        {
            MessageBox.Show(
                this,
                "Należy wybrać kategorię operacji.",
                "Brak kategorii",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Kind = SelectedKind;
        Amount = Money.Of(amount);
        CategoryId = category.Id;
        WalletId = SelectedWalletId;
        OccurredOn = _date.Value.Date;
        Description = _description.Text.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }

    /// <summary>Tworzy etykietę pola formularza.</summary>
    private static Label CreateLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3, 5, 3, 3)
    };
}
