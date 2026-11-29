#nullable disable

namespace HomeBudgetManager.WinForms.Forms;

partial class MainForm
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
        this.mainTabs = new System.Windows.Forms.TabControl();
        this.tabOperations = new System.Windows.Forms.TabPage();
        this.tabBudget = new System.Windows.Forms.TabPage();
        this.tabSavings = new System.Windows.Forms.TabPage();
        this.tabReports = new System.Windows.Forms.TabPage();
        this.tabCategories = new System.Windows.Forms.TabPage();
        this.mainTabs.SuspendLayout();
        this.SuspendLayout();
        //
        // mainTabs
        //
        this.mainTabs.Controls.Add(this.tabOperations);
        this.mainTabs.Controls.Add(this.tabBudget);
        this.mainTabs.Controls.Add(this.tabSavings);
        this.mainTabs.Controls.Add(this.tabReports);
        this.mainTabs.Controls.Add(this.tabCategories);
        this.mainTabs.Dock = System.Windows.Forms.DockStyle.Fill;
        this.mainTabs.Location = new System.Drawing.Point(0, 0);
        this.mainTabs.Name = "mainTabs";
        this.mainTabs.SelectedIndex = 0;
        this.mainTabs.Size = new System.Drawing.Size(1000, 650);
        this.mainTabs.TabIndex = 0;
        //
        // tabOperations
        //
        this.tabOperations.Location = new System.Drawing.Point(4, 26);
        this.tabOperations.Name = "tabOperations";
        this.tabOperations.Padding = new System.Windows.Forms.Padding(3);
        this.tabOperations.Size = new System.Drawing.Size(992, 620);
        this.tabOperations.TabIndex = 0;
        this.tabOperations.Text = "Operacje";
        this.tabOperations.UseVisualStyleBackColor = true;
        //
        // tabBudget
        //
        this.tabBudget.Location = new System.Drawing.Point(4, 26);
        this.tabBudget.Name = "tabBudget";
        this.tabBudget.Padding = new System.Windows.Forms.Padding(3);
        this.tabBudget.Size = new System.Drawing.Size(992, 620);
        this.tabBudget.TabIndex = 1;
        this.tabBudget.Text = "Budżet";
        this.tabBudget.UseVisualStyleBackColor = true;
        //
        // tabSavings
        //
        this.tabSavings.Location = new System.Drawing.Point(4, 26);
        this.tabSavings.Name = "tabSavings";
        this.tabSavings.Padding = new System.Windows.Forms.Padding(3);
        this.tabSavings.Size = new System.Drawing.Size(992, 620);
        this.tabSavings.TabIndex = 2;
        this.tabSavings.Text = "Oszczędności";
        this.tabSavings.UseVisualStyleBackColor = true;
        //
        // tabReports
        //
        this.tabReports.Location = new System.Drawing.Point(4, 26);
        this.tabReports.Name = "tabReports";
        this.tabReports.Padding = new System.Windows.Forms.Padding(3);
        this.tabReports.Size = new System.Drawing.Size(992, 620);
        this.tabReports.TabIndex = 3;
        this.tabReports.Text = "Raporty";
        this.tabReports.UseVisualStyleBackColor = true;
        //
        // tabCategories
        //
        this.tabCategories.Location = new System.Drawing.Point(4, 26);
        this.tabCategories.Name = "tabCategories";
        this.tabCategories.Padding = new System.Windows.Forms.Padding(3);
        this.tabCategories.Size = new System.Drawing.Size(992, 620);
        this.tabCategories.TabIndex = 4;
        this.tabCategories.Text = "Kategorie";
        this.tabCategories.UseVisualStyleBackColor = true;
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 650);
        this.Controls.Add(this.mainTabs);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Menedżer budżetu domowego i oszczędności";
        this.mainTabs.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TabControl mainTabs;
    private System.Windows.Forms.TabPage tabOperations;
    private System.Windows.Forms.TabPage tabBudget;
    private System.Windows.Forms.TabPage tabSavings;
    private System.Windows.Forms.TabPage tabReports;
    private System.Windows.Forms.TabPage tabCategories;
}
