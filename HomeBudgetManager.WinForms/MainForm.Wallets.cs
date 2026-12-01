using System.Globalization;
using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Portfele” — słownik rachunków wraz z bieżącym saldem.
/// Saldo zmienia się automatycznie po zapisaniu operacji finansowej.
/// </summary>
public partial class MainForm
{
    private DataGridView _walletsGrid = null!;
    private TextBox _walletName = null!;
    private TextBox _walletBalance = null!;
    private ComboBox _walletKind = null!;
    private int? _walletEditingId;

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

        _walletName = new TextBox { Width = 220, Margin = new Padding(3, 5, 12, 3) };
        _walletBalance = new TextBox { Width = 120, Margin = new Padding(3, 5, 12, 3) };

        _walletKind = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 170,
            Margin = new Padding(3, 4, 12, 3)
        };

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
        actions.Controls.Add(CreateButton("Nowy", (_, _) => ClearWalletForm()));
        actions.Controls.Add(CreateButton("Zapisz", (_, _) => Execute("Nie udało się zapisać portfela", SaveWallet)));
        actions.Controls.Add(CreateButton("Edytuj", (_, _) => Execute("Nie udało się wczytać portfela", EditWallet)));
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

    /// <summary>Zapisuje portfel z formularza — nowy albo edytowany.</summary>
    private void SaveWallet()
    {
        var name = _walletName.Text.Trim();
        if (name.Length == 0)
        {
            Warn("Nazwa portfela jest wymagana.");
            return;
        }

        if (!UiFormatter.TryParseAmount(_walletBalance.Text, out var balance))
        {
            Warn("Saldo musi być liczbą, np. 1500,00.");
            return;
        }

        var type = (WalletType)_walletKind.SelectedIndex;

        if (_walletEditingId.HasValue)
        {
            var wallet = _repository.GetWallets().FirstOrDefault(item => item.Id == _walletEditingId.Value);
            if (wallet is null)
            {
                Warn("Nie znaleziono portfela do edycji.");
                return;
            }

            wallet.Name = name;
            wallet.Type = type;
            wallet.Balance = Money.Of(balance);
            _repository.UpdateWallet(wallet);
        }
        else
        {
            _repository.AddWallet(name, type, Money.Of(balance));
        }

        ClearWalletForm();
        RefreshWallets();
    }

    /// <summary>Wczytuje wybrany portfel do formularza.</summary>
    private void EditWallet()
    {
        var wallet = SelectedWallet();
        if (wallet is null)
        {
            Warn("Najpierw wybierz portfel z listy.");
            return;
        }

        _walletEditingId = wallet.Id;
        _walletName.Text = wallet.Name;
        _walletKind.SelectedIndex = (int)wallet.Type;
        _walletBalance.Text = wallet.Balance.Value.ToString("0.00", CultureInfo.InvariantCulture);
    }

    /// <summary>Przygotowuje formularz do wpisania nowego portfela.</summary>
    private void ClearWalletForm()
    {
        _walletEditingId = null;
        _walletName.Clear();
        _walletBalance.Clear();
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
    }

    /// <summary>Wybrany portfel z tabeli albo <c>null</c>.</summary>
    private Wallet? SelectedWallet() => _walletsGrid.CurrentRow?.Tag as Wallet;
}
