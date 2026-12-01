namespace HomeBudgetManager.WinForms.Forms;

partial class ReportsView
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
        this.tabs = new System.Windows.Forms.TabControl();
        this.tabWydatki = new System.Windows.Forms.TabPage();
        this.tabPrzychody = new System.Windows.Forms.TabPage();
        this.tabCele = new System.Windows.Forms.TabPage();
        this.gridWydatki = new System.Windows.Forms.DataGridView();
        this.gridPrzychody = new System.Windows.Forms.DataGridView();
        this.gridCele = new System.Windows.Forms.DataGridView();
        this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.lblMiesiac = new System.Windows.Forms.Label();
        this.dtpMiesiac = new System.Windows.Forms.DateTimePicker();
        this.btnOdswiez = new System.Windows.Forms.Button();
        this.tabs.SuspendLayout();
        this.tabWydatki.SuspendLayout();
        this.tabPrzychody.SuspendLayout();
        this.tabCele.SuspendLayout();
        this.toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.gridWydatki).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.gridPrzychody).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.gridCele).BeginInit();
        this.SuspendLayout();
        //
        // tabs
        //
        this.tabs.Controls.Add(this.tabWydatki);
        this.tabs.Controls.Add(this.tabPrzychody);
        this.tabs.Controls.Add(this.tabCele);
        this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabs.Location = new System.Drawing.Point(0, 58);
        this.tabs.Name = "tabs";
        this.tabs.SelectedIndex = 0;
        this.tabs.Size = new System.Drawing.Size(992, 562);
        this.tabs.TabIndex = 1;
        //
        // tabWydatki
        //
        this.tabWydatki.Controls.Add(this.gridWydatki);
        this.tabWydatki.Location = new System.Drawing.Point(4, 26);
        this.tabWydatki.Name = "tabWydatki";
        this.tabWydatki.Padding = new System.Windows.Forms.Padding(3);
        this.tabWydatki.Size = new System.Drawing.Size(984, 532);
        this.tabWydatki.TabIndex = 0;
        this.tabWydatki.Text = "Wydatki";
        this.tabWydatki.UseVisualStyleBackColor = true;
        //
        // gridWydatki
        //
        this.gridWydatki.AllowUserToAddRows = false;
        this.gridWydatki.AllowUserToDeleteRows = false;
        this.gridWydatki.AutoGenerateColumns = false;
        this.gridWydatki.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridWydatki.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridWydatki.Location = new System.Drawing.Point(0, 0);
        this.gridWydatki.Name = "gridWydatki";
        this.gridWydatki.ReadOnly = true;
        this.gridWydatki.RowHeadersVisible = false;
        this.gridWydatki.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridWydatki.Size = new System.Drawing.Size(978, 526);
        this.gridWydatki.TabIndex = 0;
        //
        // tabPrzychody
        //
        this.tabPrzychody.Controls.Add(this.gridPrzychody);
        this.tabPrzychody.Location = new System.Drawing.Point(4, 26);
        this.tabPrzychody.Name = "tabPrzychody";
        this.tabPrzychody.Padding = new System.Windows.Forms.Padding(3);
        this.tabPrzychody.Size = new System.Drawing.Size(984, 532);
        this.tabPrzychody.TabIndex = 1;
        this.tabPrzychody.Text = "Przychody";
        this.tabPrzychody.UseVisualStyleBackColor = true;
        //
        // gridPrzychody
        //
        this.gridPrzychody.AllowUserToAddRows = false;
        this.gridPrzychody.AllowUserToDeleteRows = false;
        this.gridPrzychody.AutoGenerateColumns = false;
        this.gridPrzychody.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridPrzychody.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridPrzychody.Location = new System.Drawing.Point(0, 0);
        this.gridPrzychody.Name = "gridPrzychody";
        this.gridPrzychody.ReadOnly = true;
        this.gridPrzychody.RowHeadersVisible = false;
        this.gridPrzychody.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridPrzychody.Size = new System.Drawing.Size(978, 526);
        this.gridPrzychody.TabIndex = 0;
        //
        // tabCele
        //
        this.tabCele.Controls.Add(this.gridCele);
        this.tabCele.Location = new System.Drawing.Point(4, 26);
        this.tabCele.Name = "tabCele";
        this.tabCele.Padding = new System.Windows.Forms.Padding(3);
        this.tabCele.Size = new System.Drawing.Size(984, 532);
        this.tabCele.TabIndex = 2;
        this.tabCele.Text = "Cele oszczędnościowe";
        this.tabCele.UseVisualStyleBackColor = true;
        //
        // gridCele
        //
        this.gridCele.AllowUserToAddRows = false;
        this.gridCele.AllowUserToDeleteRows = false;
        this.gridCele.AutoGenerateColumns = false;
        this.gridCele.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.gridCele.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridCele.Location = new System.Drawing.Point(0, 0);
        this.gridCele.Name = "gridCele";
        this.gridCele.ReadOnly = true;
        this.gridCele.RowHeadersVisible = false;
        this.gridCele.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridCele.Size = new System.Drawing.Size(978, 526);
        this.gridCele.TabIndex = 0;
        //
        // toolbar
        //
        this.toolbar.Controls.Add(this.lblMiesiac);
        this.toolbar.Controls.Add(this.dtpMiesiac);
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
        // btnOdswiez
        //
        this.btnOdswiez.Location = new System.Drawing.Point(196, 12);
        this.btnOdswiez.Name = "btnOdswiez";
        this.btnOdswiez.Size = new System.Drawing.Size(90, 27);
        this.btnOdswiez.TabIndex = 2;
        this.btnOdswiez.Text = "Odśwież";
        this.btnOdswiez.UseVisualStyleBackColor = true;
        this.btnOdswiez.Click += new System.EventHandler(this.OnOdswiez);
        //
        // ReportsView
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.tabs);
        this.Controls.Add(this.toolbar);
        this.Name = "ReportsView";
        this.Size = new System.Drawing.Size(992, 620);
        this.tabs.ResumeLayout(false);
        this.tabWydatki.ResumeLayout(false);
        this.tabWydatki.PerformLayout();
        this.tabPrzychody.ResumeLayout(false);
        this.tabPrzychody.PerformLayout();
        this.tabCele.ResumeLayout(false);
        this.tabCele.PerformLayout();
        this.toolbar.ResumeLayout(false);
        this.toolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.gridWydatki).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.gridPrzychody).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.gridCele).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TabControl tabs;
    private System.Windows.Forms.TabPage tabWydatki;
    private System.Windows.Forms.TabPage tabPrzychody;
    private System.Windows.Forms.TabPage tabCele;
    private System.Windows.Forms.DataGridView gridWydatki;
    private System.Windows.Forms.DataGridView gridPrzychody;
    private System.Windows.Forms.DataGridView gridCele;
    private System.Windows.Forms.FlowLayoutPanel toolbar;
    private System.Windows.Forms.Label lblMiesiac;
    private System.Windows.Forms.DateTimePicker dtpMiesiac;
    private System.Windows.Forms.Button btnOdswiez;
}
