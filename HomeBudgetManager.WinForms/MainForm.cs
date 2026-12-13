using System.Drawing;
using System.Windows.Forms;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Services;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Główne okno aplikacji z zakładkami: Operacje, Budżet, Oszczędności,
/// Portfele, Raporty i Kategorie.
/// Klasa jest częściowa — każda zakładka ma własny plik, dzięki czemu
/// formularz pozostaje czytelny, a jednocześnie liczba klas się nie zmienia.
/// </summary>
public partial class MainForm : Form
{
    private readonly Repository _repository;
    private readonly BudgetService _budget;

    private readonly TabControl _tabs = new();
    private readonly TabPage _tabOperations = new("Operacje");
    private readonly TabPage _tabBudget = new("Budżet");
    private readonly TabPage _tabSavings = new("Oszczędności");
    private readonly TabPage _tabWallets = new("Portfele");
    private readonly TabPage _tabReports = new("Raporty");
    private readonly TabPage _tabCategories = new("Kategorie");

    /// <summary>Tworzy okno główne i buduje wszystkie zakładki.</summary>
    public MainForm(Repository repository, BudgetService budget)
    {
        _repository = repository;
        _budget = budget;

        Text = "Menedżer budżetu domowego i oszczędności";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1060, 720);
        MinimumSize = new Size(960, 640);

        _tabs.Dock = DockStyle.Fill;
        _tabs.TabPages.AddRange(new[] { _tabOperations, _tabBudget, _tabSavings, _tabWallets, _tabReports, _tabCategories });
        Controls.Add(_tabs);

        BuildOperationsTab();
        BuildBudgetTab();
        BuildSavingsTab();
        BuildWalletsTab();
        BuildReportsTab();
        BuildCategoriesTab();

        _tabs.SelectedIndexChanged += (_, _) => RefreshActiveTab();
    }

    /// <summary>
    /// Odświeża dane zakładki, na którą użytkownik przejrzal. Bez tego
    /// lista portfeli w formularzu operacji pozostawałaby nieaktualna
    /// po dodaniu portfela w zakładce „Portfele”.
    /// </summary>
    private void RefreshActiveTab()
    {
        if (_tabs.SelectedIndex == 0)
        {
            Execute("Nie udało się odświeżyć listy operacji", RefreshOperations);
        }
        else if (_tabs.SelectedIndex == 3)
        {
            Execute("Nie udało się odświeżyć listy portfeli", RefreshWallets);
        }
    }

    /// <summary>
    /// Wykonuje operację i pokazuje użytkownikowi komunikat o błędzie,
    /// gdy operacja się nie powiedzie. Błędy modelu niosą polskie opisy,
    /// więc okno nie musi ich tłumaczyć.
    /// </summary>
    private void Execute(string caption, Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                caption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    /// <summary>Pyta użytkownika o potwierdzenie operacji.</summary>
    private bool Confirm(string question, string caption)
        => MessageBox.Show(this, question, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Pokazuje komunikat informacyjny o braku zaznaczenia.</summary>
    private void Warn(string message)
        => MessageBox.Show(this, message, "Brak zaznaczenia", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Tworzy przycisk paska narzędzi.</summary>
    private static Button CreateButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(8, 3, 8, 3),
            Margin = new Padding(3, 3, 3, 3)
        };

        button.Click += onClick;
        return button;
    }

    /// <summary>Tworzy etykietę paska narzędzi.</summary>
    private static Label CreateLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        TextAlign = ContentAlignment.MiddleLeft,
        Margin = new Padding(3, 8, 3, 3)
    };

    /// <summary>Tworzy pole tekstowe formularza.</summary>
    private static TextBox CreateTextBox(int width = 110) => new()
    {
        Width = width,
        Margin = new Padding(3, 5, 10, 3)
    };

    /// <summary>Tworzy listę wyboru formularza.</summary>
    private static ComboBox CreateCombo(int width = 170) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = width,
        Margin = new Padding(3, 4, 10, 3)
    };

    /// <summary>Tworzy pole wyboru daty.</summary>
    private static DateTimePicker CreateDatePicker() => new()
    {
        Format = DateTimePickerFormat.Short,
        Width = 120,
        Margin = new Padding(3, 4, 10, 3)
    };

    /// <summary>Tworzy tabelę danych o stałej szerokości kolumn.</summary>
    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        AutoGenerateColumns = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        BorderStyle = BorderStyle.Fixed3D,
        BackgroundColor = SystemColors.Window
    };

    /// <summary>Tworzy pole wyboru miesiąca.</summary>
    private static DateTimePicker CreateMonthPicker() => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "MM/yyyy",
        ShowUpDown = true,
        Width = 110,
        Margin = new Padding(3, 4, 10, 3)
    };

    /// <summary>Tworzy poziomy pasek narzędzi.</summary>
    private static FlowLayoutPanel CreateToolbar() => new()
    {
        Dock = DockStyle.Fill,
        AutoSize = true,
        WrapContents = false,
        FlowDirection = FlowDirection.LeftToRight,
        Margin = new Padding(0)
    };

    /// <summary>
    /// Tworzy układ jednokolumnowy o zadanych wierszach — pozwala uniknąć
    /// ręcznego ustawiania Dock dla kolejnych kontrolek.
    /// </summary>
    private static TableLayoutPanel CreateLayout(int rows)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = rows,
            Padding = new Padding(10)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        return layout;
    }
}
