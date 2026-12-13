using System.Globalization;
using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Portfele” — słownik rachunków wraz z bieżącym saldem.
/// Saldo ustawia się tylko przy zakładaniu portfela; później liczy je
/// aplikacja automatycznie po każdej zapisanej operacji.
/// </summary>
public partial class MainForm
{
    private DataGridView _walletsGrid = null!;
    private TextBox _walletName = null!;
    private TextBox _walletBalance = null!;
    private ComboBox _walletKind = null!;

    /// <summary>Buduje zawartość zakładki „Portfele”.</summary>
    private void BuildWalletsTab()
    {
        _walletsGrid = CreateGrid();
        _walletsGrid.Columns.Add("name", "Portfel");
        _walletsGrid.Columns.Add("kind", "Rodzaj");
        _walletsGrid.Columns.Add("balance", "Saldo");
        _walletsGrid.Columns[0].Width = 240;
        _walletsGrid.Columns[1].Width = 180;
        _walletsGrid.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _walletsGrid.SelectionChanged += (_, _) => LoadSelectedWallet();

        _walletName = CreateTextBox(220);
        _walletBalance = CreateTextBox(120);

        _walletKind = CreateCombo(170);
        foreach (var kind in Enum.GetValues<WalletType>())
        {
            _walletKind.Items.Add(UiFormatter.FormatWalletType(kind));
        }

        _walletKind.SelectedIndex = 0;

        var form = CreateToolbar();
        form.Controls.Add(CreateLabel("Nazwa:"));
        form.Controls.Add(_walletName);
        form.Controls.Add(CreateLabel("Rodzaj:"));
        form.Controls.Add(_walletKind);
        form.Controls.Add(CreateLabel("Saldo początkowe:"));
        form.Controls.Add(_walletBalance);

        var actions = CreateToolbar();
        actions.Controls.Add(CreateButton("Dodaj", (_, _) => Execute("Nie udało się zapisać portfela", AddWallet)));
        actions.Controls.Add(CreateButton("Zaktualizuj", (_, _) => Execute("Nie udało się zapisać portfela", UpdateWallet)));
        actions.Controls.Add(CreateButton("Wyczyść", (_, _) => ClearWalletForm()));
        actions.Controls.Add(CreateButton("Usuń", (_, _) => Execute("Nie udało się usunąć portfela", DeleteWallet)));
        actions.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć listy", RefreshWallets)));

        var layout = CreateLayout(3);
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(_walletsGrid, 0, 2);

        _tabWallets.Controls.Add(layout);
    }

    /// <summary>Odświeża listę portfeli.</summary>
    private void RefreshWallets()
    {
        _walletsGrid.Rows.Clear();
        foreach (var wallet in _repository.GetWallets())
        {
            var index = _walletsGrid.Rows.Add(
                wallet.Name,
                UiFormatter.FormatWalletType(wallet.Type),
                UiFormatter.FormatMoneySigned(wallet.Balance));

            _walletsGrid.Rows[index].Tag = wallet;
        }
    }

    /// <summary>Wczytuje wybrany portfel do formularza.</summary>
    private void LoadSelectedWallet()
    {
        var wallet = SelectedWallet();
        if (wallet is null)
        {
            return;
        }

        _walletName.Text = wallet.Name;
        _walletKind.SelectedIndex = (int)wallet.Type;

        // Saldo istniejącego portfela liczy aplikacja — pole tylko pokazuje stan.
        _walletBalance.ReadOnly = true;
        _walletBalance.Text = wallet.Balance.Value.ToString("0.00", CultureInfo.InvariantCulture);
    }

    /// <summary>Dodaje nowy portfel wraz z saldem początkowym.</summary>
    private void AddWallet()
    {
        var name = _walletName.Text.Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Nazwa portfela jest wymagana.");
        }

        if (!UiFormatter.TryParseAmount(_walletBalance.Text, out var balance))
        {
            throw new ArgumentException("Saldo musi być liczbą, np. 1500,00.");
        }

        _repository.AddWallet(name, (WalletType)_walletKind.SelectedIndex, Money.Of(balance));

        ClearWalletForm();
        RefreshWallets();
        FillOperationWallets();
    }

    /// <summary>Zapisuje zmiany wybranego portfela.</summary>
    private void UpdateWallet()
    {
        var wallet = SelectedWallet();
        if (wallet is null)
        {
            Warn("Najpierw wybierz portfel z listy.");
            return;
        }

        var name = _walletName.Text.Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Nazwa portfela jest wymagana.");
        }

        wallet.Name = name;
        wallet.Type = (WalletType)_walletKind.SelectedIndex;

        _repository.UpdateWallet(wallet);
        RefreshWallets();
        FillOperationWallets();
    }

    /// <summary>Przygotowuje formularz do wpisania nowego portfela.</summary>
    private void ClearWalletForm()
    {
        _walletName.Clear();
        _walletBalance.Clear();
        _walletBalance.ReadOnly = false;
        _walletKind.SelectedIndex = 0;
        _walletName.Focus();
    }

    /// <summary>Usuwa wybrany portfel.</summary>
    private void DeleteWallet()
    {
        var wallet = SelectedWallet();
        if (wallet is null)
        {
            Warn("Najpierw wybierz portfel z listy.");
            return;
        }

        var question = $"Czy na pewno usunąć portfel „{wallet.Name}”? " +
                       "Operacje przypisane do tego portfela uniemożliwią usunięcie.";
        if (!Confirm(question, "Potwierdzenie usunięcia"))
        {
            return;
        }

        _repository.DeleteWallet(wallet.Id);
        ClearWalletForm();
        RefreshWallets();
        FillOperationWallets();
    }

    /// <summary>Wybrany portfel z tabeli albo <c>null</c>.</summary>
    private Wallet? SelectedWallet() => _walletsGrid.CurrentRow?.Tag as Wallet;
}
