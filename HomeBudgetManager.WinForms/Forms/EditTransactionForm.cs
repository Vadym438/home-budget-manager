using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms.Forms;

/// <summary>
/// Okno dodawania lub edycji operacji finansowej.
/// </summary>
public partial class EditTransactionForm : Form
{
    private const int NoWallet = -1;

    private readonly AppServices _services;
    private readonly List<Category> _categories = new();
    private readonly List<Wallet> _wallets = new();

    /// <summary>Tworzy okno dla nowej operacji.</summary>
    public EditTransactionForm(AppServices services)
        : this(services, null)
    {
    }

    /// <summary>Tworzy okno dla nowej lub edytowanej operacji.</summary>
    public EditTransactionForm(AppServices services, TransactionEditorData? data)
    {
        ArgumentNullException.ThrowIfNull(services);

        _services = services;
        InitializeComponent();

        btnOk.Click += OnOk;
        cmbKind.SelectedIndexChanged += (_, _) => FillCategoryCombo();

        LoadCatalog();
        FillKindCombo();
        FillWalletCombo();

        if (data is not null)
        {
            Apply(data);
        }
    }

    /// <summary>Dane operacji zatwierdzonej w oknie — <c>null</c>, gdy użytkownik anulował.</summary>
    public TransactionEditorData? Result { get; private set; }

    /// <summary>Wczytuje listę kategorii i portfeli z bazy danych.</summary>
    private void LoadCatalog()
    {
        var categories = _services.CategoriesService.GetAll();
        if (categories.Success)
        {
            _categories.Clear();
            _categories.AddRange(categories.Value!);
        }

        var wallets = _services.WalletsService.GetAll();
        if (wallets.Success)
        {
            _wallets.Clear();
            _wallets.AddRange(wallets.Value!);
        }
    }

    /// <summary>Wczytuje rodzaje operacji.</summary>
    private void FillKindCombo()
    {
        cmbKind.Items.Clear();
        cmbKind.Items.Add(new KindOption(TransactionKind.Expense, "Wydatek"));
        cmbKind.Items.Add(new KindOption(TransactionKind.Income, "Przychód"));
        cmbKind.SelectedIndex = 0;
    }

    /// <summary>Wczytuje do listy kategorie odpowiadające wybranemu rodzajowi operacji.</summary>
    private void FillCategoryCombo()
    {
        var kind = SelectedKind();
        var categoryKind = kind == TransactionKind.Income ? CategoryKind.Income : CategoryKind.Expense;

        cmbCategory.Items.Clear();
        foreach (var category in _categories.Where(item => item.Kind == categoryKind))
        {
            cmbCategory.Items.Add(category);
        }

        if (cmbCategory.Items.Count > 0)
        {
            cmbCategory.SelectedIndex = 0;
        }
    }

    /// <summary>Wczytuje portfele.</summary>
    private void FillWalletCombo()
    {
        cmbWallet.Items.Clear();
        cmbWallet.Items.Add(new WalletOption(NoWallet, "(bez portfela)"));

        foreach (var wallet in _wallets)
        {
            cmbWallet.Items.Add(new WalletOption(wallet.Id, $"{wallet.Name} ({UiFormatter.FormatMoney(wallet.Balance)})"));
        }

        cmbWallet.SelectedIndex = 0;
    }

    /// <summary>Wprowadza dane operacji do formularza.</summary>
    private void Apply(TransactionEditorData data)
    {
        for (var index = 0; index < cmbKind.Items.Count; index++)
        {
            if (cmbKind.Items[index] is KindOption option && option.Kind == data.Kind)
            {
                cmbKind.SelectedIndex = index;
                break;
            }
        }

        FillCategoryCombo();

        for (var index = 0; index < cmbCategory.Items.Count; index++)
        {
            if (cmbCategory.Items[index] is Category category && category.Id == data.CategoryId)
            {
                cmbCategory.SelectedIndex = index;
                break;
            }
        }

        for (var index = 0; index < cmbWallet.Items.Count; index++)
        {
            if (cmbWallet.Items[index] is WalletOption option && option.Id == data.WalletId.GetValueOrDefault(NoWallet))
            {
                cmbWallet.SelectedIndex = index;
                break;
            }
        }

        txtAmount.Text = data.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        dtpDate.Value = data.OccurredOn;
        txtDescription.Text = data.Description;
    }

    /// <summary>Wybrany rodzaj operacji.</summary>
    private TransactionKind SelectedKind()
        => cmbKind.SelectedItem is KindOption option ? option.Kind : TransactionKind.Expense;

    /// <summary>Wybrany identyfikator portfela albo <c>null</c>.</summary>
    private int? SelectedWalletId()
        => cmbWallet.SelectedItem is WalletOption option && option.Id != NoWallet ? option.Id : null;

    /// <summary>Obsługuje zatwierdzenie formularza.</summary>
    private void OnOk(object? sender, EventArgs e)
    {
        if (!UiFormatter.TryParseAmount(txtAmount.Text, out var amount))
        {
            MessageBox.Show(
                this,
                "Kwota musi być liczbą, np. 49,99.",
                "Niepoprawna kwota",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (cmbCategory.SelectedItem is not Category category)
        {
            MessageBox.Show(
                this,
                "Należy wybrać kategorię operacji.",
                "Brak kategorii",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Result = new TransactionEditorData(
            SelectedKind(),
            amount,
            category.Id,
            SelectedWalletId(),
            dtpDate.Value.Date,
            txtDescription.Text.Trim());

        DialogResult = DialogResult.OK;
        Close();
    }

    /// <summary>Element listy rodzaju operacji.</summary>
    private sealed record KindOption(TransactionKind Kind, string Text)
    {
        /// <inheritdoc />
        public override string ToString() => Text;
    }

    /// <summary>Element listy portfeli.</summary>
    private sealed record WalletOption(int Id, string Text)
    {
        /// <inheritdoc />
        public override string ToString() => Text;
    }
}
