namespace HomeBudgetManager.WinForms.Forms;

partial class EditTransactionForm
{
    /// <summary>
    ///  Wymagana zmienna projektanta.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Zwalnianie używanych zasobów.
    /// </summary>
    /// <param name="disposing">true, jeśli zasoby są zwalniane ręcznie; w przeciwnym razie — false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Wymagana metoda projektanta — nie edytować ręcznie.
    /// </summary>
    private void InitializeComponent()
    {
        this.lblKind = new System.Windows.Forms.Label();
        this.cmbKind = new System.Windows.Forms.ComboBox();
        this.lblAmount = new System.Windows.Forms.Label();
        this.txtAmount = new System.Windows.Forms.TextBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.lblWallet = new System.Windows.Forms.Label();
        this.cmbWallet = new System.Windows.Forms.ComboBox();
        this.lblDate = new System.Windows.Forms.Label();
        this.dtpDate = new System.Windows.Forms.DateTimePicker();
        this.lblDescription = new System.Windows.Forms.Label();
        this.txtDescription = new System.Windows.Forms.TextBox();
        this.btnOk = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.panel = new System.Windows.Forms.TableLayoutPanel();
        this.panel.SuspendLayout();
        this.SuspendLayout();
        //
        // panel
        //
        this.panel.ColumnCount = 2;
        this.panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
        this.panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panel.Controls.Add(this.lblKind, 0, 0);
        this.panel.Controls.Add(this.cmbKind, 1, 0);
        this.panel.Controls.Add(this.lblAmount, 0, 1);
        this.panel.Controls.Add(this.txtAmount, 1, 1);
        this.panel.Controls.Add(this.lblCategory, 0, 2);
        this.panel.Controls.Add(this.cmbCategory, 1, 2);
        this.panel.Controls.Add(this.lblWallet, 0, 3);
        this.panel.Controls.Add(this.cmbWallet, 1, 3);
        this.panel.Controls.Add(this.lblDate, 0, 4);
        this.panel.Controls.Add(this.dtpDate, 1, 4);
        this.panel.Controls.Add(this.lblDescription, 0, 5);
        this.panel.Controls.Add(this.txtDescription, 1, 5);
        this.panel.Dock = System.Windows.Forms.DockStyle.Top;
        this.panel.Location = new System.Drawing.Point(12, 12);
        this.panel.Name = "panel";
        this.panel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
        this.panel.RowCount = 6;
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.Size = new System.Drawing.Size(438, 160);
        this.panel.TabIndex = 0;
        //
        // lblKind
        //
        this.lblKind.AutoSize = true;
        this.lblKind.Location = new System.Drawing.Point(3, 5);
        this.lblKind.Name = "lblKind";
        this.lblKind.Size = new System.Drawing.Size(69, 13);
        this.lblKind.TabIndex = 0;
        this.lblKind.Text = "Rodzaj:";
        //
        // cmbKind
        //
        this.cmbKind.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbKind.FormattingEnabled = true;
        this.cmbKind.Location = new System.Drawing.Point(143, 2);
        this.cmbKind.Name = "cmbKind";
        this.cmbKind.Size = new System.Drawing.Size(283, 21);
        this.cmbKind.TabIndex = 1;
        //
        // lblAmount
        //
        this.lblAmount.AutoSize = true;
        this.lblAmount.Location = new System.Drawing.Point(3, 28);
        this.lblAmount.Name = "lblAmount";
        this.lblAmount.Size = new System.Drawing.Size(69, 13);
        this.lblAmount.TabIndex = 2;
        this.lblAmount.Text = "Kwota:";
        //
        // txtAmount
        //
        this.txtAmount.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtAmount.Location = new System.Drawing.Point(143, 25);
        this.txtAmount.Name = "txtAmount";
        this.txtAmount.Size = new System.Drawing.Size(283, 21);
        this.txtAmount.TabIndex = 3;
        //
        // lblCategory
        //
        this.lblCategory.AutoSize = true;
        this.lblCategory.Location = new System.Drawing.Point(3, 51);
        this.lblCategory.Name = "lblCategory";
        this.lblCategory.Size = new System.Drawing.Size(69, 13);
        this.lblCategory.TabIndex = 4;
        this.lblCategory.Text = "Kategoria:";
        //
        // cmbCategory
        //
        this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbCategory.FormattingEnabled = true;
        this.cmbCategory.Location = new System.Drawing.Point(143, 48);
        this.cmbCategory.Name = "cmbCategory";
        this.cmbCategory.Size = new System.Drawing.Size(283, 21);
        this.cmbCategory.TabIndex = 5;
        //
        // lblWallet
        //
        this.lblWallet.AutoSize = true;
        this.lblWallet.Location = new System.Drawing.Point(3, 74);
        this.lblWallet.Name = "lblWallet";
        this.lblWallet.Size = new System.Drawing.Size(69, 13);
        this.lblWallet.TabIndex = 6;
        this.lblWallet.Text = "Portfel:";
        //
        // cmbWallet
        //
        this.cmbWallet.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbWallet.FormattingEnabled = true;
        this.cmbWallet.Location = new System.Drawing.Point(143, 71);
        this.cmbWallet.Name = "cmbWallet";
        this.cmbWallet.Size = new System.Drawing.Size(283, 21);
        this.cmbWallet.TabIndex = 7;
        //
        // lblDate
        //
        this.lblDate.AutoSize = true;
        this.lblDate.Location = new System.Drawing.Point(3, 97);
        this.lblDate.Name = "lblDate";
        this.lblDate.Size = new System.Drawing.Size(69, 13);
        this.lblDate.TabIndex = 8;
        this.lblDate.Text = "Data:";
        //
        // dtpDate
        //
        this.dtpDate.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDate.Location = new System.Drawing.Point(143, 94);
        this.dtpDate.Name = "dtpDate";
        this.dtpDate.Size = new System.Drawing.Size(283, 21);
        this.dtpDate.TabIndex = 9;
        //
        // lblDescription
        //
        this.lblDescription.AutoSize = true;
        this.lblDescription.Location = new System.Drawing.Point(3, 120);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new System.Drawing.Size(69, 13);
        this.lblDescription.TabIndex = 10;
        this.lblDescription.Text = "Opis:";
        //
        // txtDescription
        //
        this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtDescription.Location = new System.Drawing.Point(143, 117);
        this.txtDescription.Name = "txtDescription";
        this.txtDescription.Size = new System.Drawing.Size(283, 21);
        this.txtDescription.TabIndex = 11;
        //
        // btnOk
        //
        this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.btnOk.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnOk.Location = new System.Drawing.Point(290, 384);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new System.Drawing.Size(110, 27);
        this.btnOk.TabIndex = 12;
        this.btnOk.Text = "Zapisz";
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnCancel.Location = new System.Drawing.Point(180, 384);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(110, 27);
        this.btnCancel.TabIndex = 13;
        this.btnCancel.Text = "Anuluj";
        //
        // EditTransactionForm
        //
        this.AcceptButton = this.btnOk;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(462, 423);
        this.Controls.Add(this.panel);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.btnCancel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "EditTransactionForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Operacja finansowa";
        this.panel.ResumeLayout(false);
        this.panel.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel panel;
    private System.Windows.Forms.Label lblKind;
    private System.Windows.Forms.ComboBox cmbKind;
    private System.Windows.Forms.Label lblAmount;
    private System.Windows.Forms.TextBox txtAmount;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblWallet;
    private System.Windows.Forms.ComboBox cmbWallet;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblDescription;
    private System.Windows.Forms.TextBox txtDescription;
    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;
}
