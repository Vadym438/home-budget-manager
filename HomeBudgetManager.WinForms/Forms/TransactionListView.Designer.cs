namespace HomeBudgetManager.WinForms.Forms;

partial class TransactionListView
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
        this.lblSummary = new System.Windows.Forms.Label();
        this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.lblMiesiac = new System.Windows.Forms.Label();
        this.dtpMiesiac = new System.Windows.Forms.DateTimePicker();
        this.btnDodaj = new System.Windows.Forms.Button();
        this.btnEdytuj = new System.Windows.Forms.Button();
        this.btnUsun = new System.Windows.Forms.Button();
        this.btnOdswiez = new System.Windows.Forms.Button();
        this.toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
        this.SuspendLayout();
        //
        // grid
        //
        this.grid.AllowUserToAddRows = false;
        this.grid.AllowUserToDeleteRows = false;
        this.grid.AllowUserToResizeRows = false;
        this.grid.AutoGenerateColumns = false;
        this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grid.Location = new System.Drawing.Point(0, 84);
        this.grid.Name = "grid";
        this.grid.ReadOnly = true;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.grid.Size = new System.Drawing.Size(992, 536);
        this.grid.TabIndex = 2;
        //
        // lblSummary
        //
        this.lblSummary.AutoSize = true;
        this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblSummary.Location = new System.Drawing.Point(0, 58);
        this.lblSummary.Name = "lblSummary";
        this.lblSummary.Padding = new System.Windows.Forms.Padding(6, 6, 0, 6);
        this.lblSummary.Size = new System.Drawing.Size(992, 26);
        this.lblSummary.TabIndex = 1;
        this.lblSummary.Text = "Brak danych.";
        //
        // toolbar
        //
        this.toolbar.Controls.Add(this.lblMiesiac);
        this.toolbar.Controls.Add(this.dtpMiesiac);
        this.toolbar.Controls.Add(this.btnDodaj);
        this.toolbar.Controls.Add(this.btnEdytuj);
        this.toolbar.Controls.Add(this.btnUsun);
        this.toolbar.Controls.Add(this.btnOdswiez);
        this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this.toolbar.Location = new System.Drawing.Point(0, 0);
        this.toolbar.Name = "toolbar";
        this.toolbar.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
        this.toolbar.Size = new System.Drawing.Size(992, 58);
        this.toolbar.TabIndex = 0;
        this.toolbar.WrapContents = false;
        //
        // lblMiesiac
        //
        this.lblMiesiac.AutoSize = true;
        this.lblMiesiac.Location = new System.Drawing.Point(9, 19);
        this.lblMiesiac.Name = "lblMiesiac";
        this.lblMiesiac.Size = new System.Drawing.Size(59, 13);
        this.lblMiesiac.TabIndex = 0;
        this.lblMiesiac.Text = "Miesiąc:";
        //
        // dtpMiesiac
        //
        this.dtpMiesiac.CustomFormat = "yyyy-MM";
        this.dtpMiesiac.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpMiesiac.Location = new System.Drawing.Point(72, 15);
        this.dtpMiesiac.Name = "dtpMiesiac";
        this.dtpMiesiac.Size = new System.Drawing.Size(110, 21);
        this.dtpMiesiac.TabIndex = 1;
        this.dtpMiesiac.ValueChanged += new System.EventHandler(this.OnMiesiacChanged);
        //
        // btnDodaj
        //
        this.btnDodaj.Location = new System.Drawing.Point(196, 12);
        this.btnDodaj.Name = "btnDodaj";
        this.btnDodaj.Size = new System.Drawing.Size(90, 27);
        this.btnDodaj.TabIndex = 2;
        this.btnDodaj.Text = "Dodaj";
        this.btnDodaj.UseVisualStyleBackColor = true;
        this.btnDodaj.Click += new System.EventHandler(this.OnDodaj);
        //
        // btnEdytuj
        //
        this.btnEdytuj.Location = new System.Drawing.Point(292, 12);
        this.btnEdytuj.Name = "btnEdytuj";
        this.btnEdytuj.Size = new System.Drawing.Size(90, 27);
        this.btnEdytuj.TabIndex = 3;
        this.btnEdytuj.Text = "Edytuj";
        this.btnEdytuj.UseVisualStyleBackColor = true;
        this.btnEdytuj.Click += new System.EventHandler(this.OnEdytuj);
        //
        // btnUsun
        //
        this.btnUsun.Location = new System.Drawing.Point(388, 12);
        this.btnUsun.Name = "btnUsun";
        this.btnUsun.Size = new System.Drawing.Size(90, 27);
        this.btnUsun.TabIndex = 4;
        this.btnUsun.Text = "Usuń";
        this.btnUsun.UseVisualStyleBackColor = true;
        this.btnUsun.Click += new System.EventHandler(this.OnUsun);
        //
        // btnOdswiez
        //
        this.btnOdswiez.Location = new System.Drawing.Point(484, 12);
        this.btnOdswiez.Name = "btnOdswiez";
        this.btnOdswiez.Size = new System.Drawing.Size(90, 27);
        this.btnOdswiez.TabIndex = 5;
        this.btnOdswiez.Text = "Odśwież";
        this.btnOdswiez.UseVisualStyleBackColor = true;
        this.btnOdswiez.Click += new System.EventHandler(this.OnOdswiez);
        //
        // TransactionListView
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grid);
        this.Controls.Add(this.lblSummary);
        this.Controls.Add(this.toolbar);
        this.Name = "TransactionListView";
        this.Size = new System.Drawing.Size(992, 620);
        this.toolbar.ResumeLayout(false);
        this.toolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.FlowLayoutPanel toolbar;
    private System.Windows.Forms.Label lblMiesiac;
    private System.Windows.Forms.DateTimePicker dtpMiesiac;
    private System.Windows.Forms.Button btnDodaj;
    private System.Windows.Forms.Button btnEdytuj;
    private System.Windows.Forms.Button btnUsun;
    private System.Windows.Forms.Button btnOdswiez;
}
