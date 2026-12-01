namespace HomeBudgetManager.WinForms.Forms;

partial class SavingsGoalView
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
        this.grid = new System.Windows.Forms.DataGridView();
        this.addPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.chkTermin = new System.Windows.Forms.CheckBox();
        this.dtpTermin = new System.Windows.Forms.DateTimePicker();
        this.btnDodajCel = new System.Windows.Forms.Button();
        this.txtKwota = new System.Windows.Forms.TextBox();
        this.lblKwota = new System.Windows.Forms.Label();
        this.txtNazwa = new System.Windows.Forms.TextBox();
        this.lblNazwa = new System.Windows.Forms.Label();
        this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.btnOdswiez = new System.Windows.Forms.Button();
        this.btnWplac = new System.Windows.Forms.Button();
        this.btnNowyCel = new System.Windows.Forms.Button();
        this.toolbar.SuspendLayout();
        this.addPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
        this.SuspendLayout();
        //
        // grid
        //
        this.grid.AllowUserToAddRows = false;
        this.grid.AllowUserToDeleteRows = false;
        this.grid.AutoGenerateColumns = false;
        this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grid.Location = new System.Drawing.Point(0, 118);
        this.grid.Name = "grid";
        this.grid.ReadOnly = true;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.grid.Size = new System.Drawing.Size(992, 502);
        this.grid.TabIndex = 3;
        //
        // addPanel
        //
        this.addPanel.Controls.Add(this.lblNazwa);
        this.addPanel.Controls.Add(this.txtNazwa);
        this.addPanel.Controls.Add(this.lblKwota);
        this.addPanel.Controls.Add(this.txtKwota);
        this.addPanel.Controls.Add(this.chkTermin);
        this.addPanel.Controls.Add(this.dtpTermin);
        this.addPanel.Controls.Add(this.btnDodajCel);
        this.addPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.addPanel.Location = new System.Drawing.Point(0, 58);
        this.addPanel.Name = "addPanel";
        this.addPanel.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
        this.addPanel.Size = new System.Drawing.Size(992, 60);
        this.addPanel.TabIndex = 2;
        this.addPanel.WrapContents = false;
        //
        // lblNazwa
        //
        this.lblNazwa.AutoSize = true;
        this.lblNazwa.Location = new System.Drawing.Point(9, 22);
        this.lblNazwa.Name = "lblNazwa";
        this.lblNazwa.Size = new System.Drawing.Size(34, 13);
        this.lblNazwa.TabIndex = 0;
        this.lblNazwa.Text = "Cel:";
        //
        // txtNazwa
        //
        this.txtNazwa.Location = new System.Drawing.Point(47, 18);
        this.txtNazwa.Name = "txtNazwa";
        this.txtNazwa.Size = new System.Drawing.Size(180, 21);
        this.txtNazwa.TabIndex = 1;
        //
        // lblKwota
        //
        this.lblKwota.AutoSize = true;
        this.lblKwota.Location = new System.Drawing.Point(237, 22);
        this.lblKwota.Name = "lblKwota";
        this.lblKwota.Size = new System.Drawing.Size(99, 13);
        this.lblKwota.TabIndex = 2;
        this.lblKwota.Text = "Kwota docelowa:";
        //
        // txtKwota
        //
        this.txtKwota.Location = new System.Drawing.Point(340, 18);
        this.txtKwota.Name = "txtKwota";
        this.txtKwota.Size = new System.Drawing.Size(110, 21);
        this.txtKwota.TabIndex = 3;
        //
        // chkTermin
        //
        this.chkTermin.AutoSize = true;
        this.chkTermin.Location = new System.Drawing.Point(460, 22);
        this.chkTermin.Name = "chkTermin";
        this.chkTermin.Size = new System.Drawing.Size(70, 17);
        this.chkTermin.TabIndex = 4;
        this.chkTermin.Text = "Termin:";
        this.chkTermin.UseVisualStyleBackColor = true;
        this.chkTermin.CheckedChanged += new System.EventHandler(this.OnTerminChanged);
        //
        // dtpTermin
        //
        this.dtpTermin.Enabled = false;
        this.dtpTermin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTermin.Location = new System.Drawing.Point(534, 18);
        this.dtpTermin.Name = "dtpTermin";
        this.dtpTermin.ShowUpDown = true;
        this.dtpTermin.Size = new System.Drawing.Size(110, 21);
        this.dtpTermin.TabIndex = 5;
        //
        // btnDodajCel
        //
        this.btnDodajCel.Location = new System.Drawing.Point(654, 15);
        this.btnDodajCel.Name = "btnDodajCel";
        this.btnDodajCel.Size = new System.Drawing.Size(110, 27);
        this.btnDodajCel.TabIndex = 6;
        this.btnDodajCel.Text = "Dodaj cel";
        this.btnDodajCel.UseVisualStyleBackColor = true;
        this.btnDodajCel.Click += new System.EventHandler(this.OnDodajCel);
        //
        // toolbar
        //
        this.toolbar.Controls.Add(this.btnNowyCel);
        this.toolbar.Controls.Add(this.btnWplac);
        this.toolbar.Controls.Add(this.btnOdswiez);
        this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this.toolbar.Location = new System.Drawing.Point(0, 0);
        this.toolbar.Name = "toolbar";
        this.toolbar.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
        this.toolbar.Size = new System.Drawing.Size(992, 58);
        this.toolbar.TabIndex = 1;
        this.toolbar.WrapContents = false;
        //
        // btnNowyCel
        //
        this.btnNowyCel.Location = new System.Drawing.Point(12, 12);
        this.btnNowyCel.Name = "btnNowyCel";
        this.btnNowyCel.Size = new System.Drawing.Size(120, 27);
        this.btnNowyCel.TabIndex = 0;
        this.btnNowyCel.Text = "Nowy cel";
        this.btnNowyCel.UseVisualStyleBackColor = true;
        this.btnNowyCel.Click += new System.EventHandler(this.OnNowyCel);
        //
        // btnWplac
        //
        this.btnWplac.Location = new System.Drawing.Point(138, 12);
        this.btnWplac.Name = "btnWplac";
        this.btnWplac.Size = new System.Drawing.Size(120, 27);
        this.btnWplac.TabIndex = 1;
        this.btnWplac.Text = "Wpłata";
        this.btnWplac.UseVisualStyleBackColor = true;
        this.btnWplac.Click += new System.EventHandler(this.OnWplac);
        //
        // btnOdswiez
        //
        this.btnOdswiez.Location = new System.Drawing.Point(264, 12);
        this.btnOdswiez.Name = "btnOdswiez";
        this.btnOdswiez.Size = new System.Drawing.Size(90, 27);
        this.btnOdswiez.TabIndex = 2;
        this.btnOdswiez.Text = "Odśwież";
        this.btnOdswiez.UseVisualStyleBackColor = true;
        this.btnOdswiez.Click += new System.EventHandler(this.OnOdswiez);
        //
        // SavingsGoalView
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grid);
        this.Controls.Add(this.addPanel);
        this.Controls.Add(this.toolbar);
        this.Name = "SavingsGoalView";
        this.Size = new System.Drawing.Size(992, 620);
        this.toolbar.ResumeLayout(false);
        this.toolbar.PerformLayout();
        this.addPanel.ResumeLayout(false);
        this.addPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.FlowLayoutPanel addPanel;
    private System.Windows.Forms.CheckBox chkTermin;
    private System.Windows.Forms.DateTimePicker dtpTermin;
    private System.Windows.Forms.Button btnDodajCel;
    private System.Windows.Forms.TextBox txtKwota;
    private System.Windows.Forms.Label lblKwota;
    private System.Windows.Forms.TextBox txtNazwa;
    private System.Windows.Forms.Label lblNazwa;
    private System.Windows.Forms.FlowLayoutPanel toolbar;
    private System.Windows.Forms.Button btnOdswiez;
    private System.Windows.Forms.Button btnWplac;
    private System.Windows.Forms.Button btnNowyCel;
}
