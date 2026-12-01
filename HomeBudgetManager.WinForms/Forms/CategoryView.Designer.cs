namespace HomeBudgetManager.WinForms.Forms;

partial class CategoryView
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
        this.editPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.btnNowy = new System.Windows.Forms.Button();
        this.btnZapisz = new System.Windows.Forms.Button();
        this.cmbParent = new System.Windows.Forms.ComboBox();
        this.lblParent = new System.Windows.Forms.Label();
        this.cmbKind = new System.Windows.Forms.ComboBox();
        this.lblKind = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblName = new System.Windows.Forms.Label();
        this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.btnUsun = new System.Windows.Forms.Button();
        this.btnArchiwizuj = new System.Windows.Forms.Button();
        this.btnEdytuj = new System.Windows.Forms.Button();
        this.btnOdswiez = new System.Windows.Forms.Button();
        this.toolbar.SuspendLayout();
        this.editPanel.SuspendLayout();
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
        // editPanel
        //
        this.editPanel.Controls.Add(this.lblName);
        this.editPanel.Controls.Add(this.txtName);
        this.editPanel.Controls.Add(this.lblKind);
        this.editPanel.Controls.Add(this.cmbKind);
        this.editPanel.Controls.Add(this.lblParent);
        this.editPanel.Controls.Add(this.cmbParent);
        this.editPanel.Controls.Add(this.btnZapisz);
        this.editPanel.Controls.Add(this.btnNowy);
        this.editPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.editPanel.Location = new System.Drawing.Point(0, 58);
        this.editPanel.Name = "editPanel";
        this.editPanel.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
        this.editPanel.Size = new System.Drawing.Size(992, 60);
        this.editPanel.TabIndex = 2;
        this.editPanel.WrapContents = false;
        //
        // lblName
        //
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(9, 22);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(59, 13);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Nazwa:";
        //
        // txtName
        //
        this.txtName.Location = new System.Drawing.Point(72, 18);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(180, 21);
        this.txtName.TabIndex = 1;
        //
        // lblKind
        //
        this.lblKind.AutoSize = true;
        this.lblKind.Location = new System.Drawing.Point(262, 22);
        this.lblKind.Name = "lblKind";
        this.lblKind.Size = new System.Drawing.Size(75, 13);
        this.lblKind.TabIndex = 2;
        this.lblKind.Text = "Rodzaj:";
        //
        // cmbKind
        //
        this.cmbKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKind.FormattingEnabled = true;
        this.cmbKind.Location = new System.Drawing.Point(341, 18);
        this.cmbKind.Name = "cmbKind";
        this.cmbKind.Size = new System.Drawing.Size(140, 21);
        this.cmbKind.TabIndex = 3;
        //
        // lblParent
        //
        this.lblParent.AutoSize = true;
        this.lblParent.Location = new System.Drawing.Point(491, 22);
        this.lblParent.Name = "lblParent";
        this.lblParent.Size = new System.Drawing.Size(69, 13);
        this.lblParent.TabIndex = 4;
        this.lblParent.Text = "Nadrzędna:";
        //
        // cmbParent
        //
        this.cmbParent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbParent.FormattingEnabled = true;
        this.cmbParent.Location = new System.Drawing.Point(564, 18);
        this.cmbParent.Name = "cmbParent";
        this.cmbParent.Size = new System.Drawing.Size(180, 21);
        this.cmbParent.TabIndex = 5;
        //
        // btnZapisz
        //
        this.btnZapisz.Location = new System.Drawing.Point(754, 15);
        this.btnZapisz.Name = "btnZapisz";
        this.btnZapisz.Size = new System.Drawing.Size(100, 27);
        this.btnZapisz.TabIndex = 6;
        this.btnZapisz.Text = "Zapisz";
        this.btnZapisz.UseVisualStyleBackColor = true;
        this.btnZapisz.Click += new System.EventHandler(this.OnZapisz);
        //
        // btnNowy
        //
        this.btnNowy.Location = new System.Drawing.Point(860, 15);
        this.btnNowy.Name = "btnNowy";
        this.btnNowy.Size = new System.Drawing.Size(100, 27);
        this.btnNowy.TabIndex = 7;
        this.btnNowy.Text = "Nowy";
        this.btnNowy.UseVisualStyleBackColor = true;
        this.btnNowy.Click += new System.EventHandler(this.OnNowy);
        //
        // toolbar
        //
        this.toolbar.Controls.Add(this.btnEdytuj);
        this.toolbar.Controls.Add(this.btnArchiwizuj);
        this.toolbar.Controls.Add(this.btnUsun);
        this.toolbar.Controls.Add(this.btnOdswiez);
        this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this.toolbar.Location = new System.Drawing.Point(0, 0);
        this.toolbar.Name = "toolbar";
        this.toolbar.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
        this.toolbar.Size = new System.Drawing.Size(992, 58);
        this.toolbar.TabIndex = 1;
        this.toolbar.WrapContents = false;
        //
        // btnEdytuj
        //
        this.btnEdytuj.Location = new System.Drawing.Point(12, 12);
        this.btnEdytuj.Name = "btnEdytuj";
        this.btnEdytuj.Size = new System.Drawing.Size(90, 27);
        this.btnEdytuj.TabIndex = 0;
        this.btnEdytuj.Text = "Edytuj";
        this.btnEdytuj.UseVisualStyleBackColor = true;
        this.btnEdytuj.Click += new System.EventHandler(this.OnEdytuj);
        //
        // btnArchiwizuj
        //
        this.btnArchiwizuj.Location = new System.Drawing.Point(108, 12);
        this.btnArchiwizuj.Name = "btnArchiwizuj";
        this.btnArchiwizuj.Size = new System.Drawing.Size(110, 27);
        this.btnArchiwizuj.TabIndex = 1;
        this.btnArchiwizuj.Text = "Archiwizuj";
        this.btnArchiwizuj.UseVisualStyleBackColor = true;
        this.btnArchiwizuj.Click += new System.EventHandler(this.OnArchiwizuj);
        //
        // btnUsun
        //
        this.btnUsun.Location = new System.Drawing.Point(224, 12);
        this.btnUsun.Name = "btnUsun";
        this.btnUsun.Size = new System.Drawing.Size(90, 27);
        this.btnUsun.TabIndex = 2;
        this.btnUsun.Text = "Usuń";
        this.btnUsun.UseVisualStyleBackColor = true;
        this.btnUsun.Click += new System.EventHandler(this.OnUsun);
        //
        // btnOdswiez
        //
        this.btnOdswiez.Location = new System.Drawing.Point(320, 12);
        this.btnOdswiez.Name = "btnOdswiez";
        this.btnOdswiez.Size = new System.Drawing.Size(90, 27);
        this.btnOdswiez.TabIndex = 3;
        this.btnOdswiez.Text = "Odśwież";
        this.btnOdswiez.UseVisualStyleBackColor = true;
        this.btnOdswiez.Click += new System.EventHandler(this.OnOdswiez);
        //
        // CategoryView
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grid);
        this.Controls.Add(this.editPanel);
        this.Controls.Add(this.toolbar);
        this.Name = "CategoryView";
        this.Size = new System.Drawing.Size(992, 620);
        this.toolbar.ResumeLayout(false);
        this.toolbar.PerformLayout();
        this.editPanel.ResumeLayout(false);
        this.editPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.FlowLayoutPanel editPanel;
    private System.Windows.Forms.Button btnNowy;
    private System.Windows.Forms.Button btnZapisz;
    private System.Windows.Forms.ComboBox cmbParent;
    private System.Windows.Forms.Label lblParent;
    private System.Windows.Forms.ComboBox cmbKind;
    private System.Windows.Forms.Label lblKind;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.FlowLayoutPanel toolbar;
    private System.Windows.Forms.Button btnUsun;
    private System.Windows.Forms.Button btnArchiwizuj;
    private System.Windows.Forms.Button btnEdytuj;
    private System.Windows.Forms.Button btnOdswiez;
}
