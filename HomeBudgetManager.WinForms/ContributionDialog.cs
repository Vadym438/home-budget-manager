using System.Drawing;
using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Okno rejestracji wpłaty na cel oszczędnościowy.
/// Zatwierdzone dane udostępnia jako zwykłe właściwości.
/// </summary>
public sealed class ContributionDialog : Form
{
    private readonly TextBox _amount = new() { Dock = DockStyle.Fill };
    private readonly DateTimePicker _date = new() { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
    private readonly TextBox _note = new() { Dock = DockStyle.Fill };

    /// <summary>Tworzy okno wpłaty dla wskazanego celu.</summary>
    public ContributionDialog(string goalName, Money targetAmount)
    {
        ArgumentNullException.ThrowIfNull(targetAmount);

        Text = "Wpłata na cel oszczędnościowy";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(430, 230);

        _date.Value = DateTime.Today;

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12, 12, 12, 4)
        };

        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (var row = 0; row < 4; row++)
        {
            fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        fields.Controls.Add(CreateLabel("Cel:"), 0, 0);
        fields.Controls.Add(new Label
        {
            Text = $"{goalName} ({UiFormatter.FormatMoney(targetAmount)})",
            AutoSize = true,
            Margin = new Padding(3, 5, 3, 3)
        }, 1, 0);
        fields.Controls.Add(CreateLabel("Kwota wpłaty:"), 0, 1);
        fields.Controls.Add(_amount, 1, 1);
        fields.Controls.Add(CreateLabel("Data wpłaty:"), 0, 2);
        fields.Controls.Add(_date, 1, 2);
        fields.Controls.Add(CreateLabel("Notatka:"), 0, 3);
        fields.Controls.Add(_note, 1, 3);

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
    }

    /// <summary>Kwota zatwierdzonej wpłaty.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Data zatwierdzonej wpłaty.</summary>
    public DateTime ContributedOn { get; private set; } = DateTime.Today;

    /// <summary>Notatka do zatwierdzonej wpłaty.</summary>
    public string Note { get; private set; } = string.Empty;

    /// <summary>Obsługuje zatwierdzenie formularza.</summary>
    private void OnAccept(object? sender, EventArgs e)
    {
        if (!UiFormatter.TryParseAmount(_amount.Text, out var amount) || amount <= 0m)
        {
            MessageBox.Show(
                this,
                "Kwota wpłaty musi być liczbą większą od zera.",
                "Niepoprawna kwota",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Amount = amount;
        ContributedOn = _date.Value.Date;
        Note = _note.Text.Trim();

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
