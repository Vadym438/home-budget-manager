namespace HomeBudgetManager.WinForms.Forms;

partial class AddContributionForm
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
        this.panel = new System.Windows.Forms.TableLayoutPanel();
        this.lblGoal = new System.Windows.Forms.Label();
        this.lblGoalName = new System.Windows.Forms.Label();
        this.lblAmount = new System.Windows.Forms.Label();
        this.txtAmount = new System.Windows.Forms.TextBox();
        this.lblDate = new System.Windows.Forms.Label();
        this.dtpDate = new System.Windows.Forms.DateTimePicker();
        this.lblNote = new System.Windows.Forms.Label();
        this.txtNote = new System.Windows.Forms.TextBox();
        this.btnOk = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.panel.SuspendLayout();
        this.SuspendLayout();
        //
        // panel
        //
        this.panel.ColumnCount = 2;
        this.panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
        this.panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panel.Controls.Add(this.lblGoal, 0, 0);
        this.panel.Controls.Add(this.lblGoalName, 1, 0);
        this.panel.Controls.Add(this.lblAmount, 0, 1);
        this.panel.Controls.Add(this.txtAmount, 1, 1);
        this.panel.Controls.Add(this.lblDate, 0, 2);
        this.panel.Controls.Add(this.dtpDate, 1, 2);
        this.panel.Controls.Add(this.lblNote, 0, 3);
        this.panel.Controls.Add(this.txtNote, 1, 3);
        this.panel.Dock = System.Windows.Forms.DockStyle.Top;
        this.panel.Location = new System.Drawing.Point(12, 12);
        this.panel.Name = "panel";
        this.panel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
        this.panel.RowCount = 4;
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.panel.Size = new System.Drawing.Size(428, 132);
        this.panel.TabIndex = 0;
        //
        // lblGoal
        //
        this.lblGoal.AutoSize = true;
        this.lblGoal.Location = new System.Drawing.Point(3, 5);
        this.lblGoal.Name = "lblGoal";
        this.lblGoal.Size = new System.Drawing.Size(75, 13);
        this.lblGoal.TabIndex = 0;
        this.lblGoal.Text = "Cel oszczędnościowy:";
        //
        // lblGoalName
        //
        this.lblGoalName.AutoSize = true;
        this.lblGoalName.Location = new System.Drawing.Point(123, 5);
        this.lblGoalName.Name = "lblGoalName";
        this.lblGoalName.Size = new System.Drawing.Size(107, 13);
        this.lblGoalName.TabIndex = 9;
        this.lblGoalName.Text = "-";
        //
        // lblAmount
        //
        this.lblAmount.AutoSize = true;
        this.lblAmount.Location = new System.Drawing.Point(3, 28);
        this.lblAmount.Name = "lblAmount";
        this.lblAmount.Size = new System.Drawing.Size(53, 13);
        this.lblAmount.TabIndex = 1;
        this.lblAmount.Text = "Kwota:";
        //
        // txtAmount
        //
        this.txtAmount.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtAmount.Location = new System.Drawing.Point(123, 25);
        this.txtAmount.Name = "txtAmount";
        this.txtAmount.Size = new System.Drawing.Size(293, 21);
        this.txtAmount.TabIndex = 2;
        //
        // lblDate
        //
        this.lblDate.AutoSize = true;
        this.lblDate.Location = new System.Drawing.Point(3, 51);
        this.lblDate.Name = "lblDate";
        this.lblDate.Size = new System.Drawing.Size(69, 13);
        this.lblDate.TabIndex = 3;
        this.lblDate.Text = "Data wpłaty:";
        //
        // dtpDate
        //
        this.dtpDate.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDate.Location = new System.Drawing.Point(123, 48);
        this.dtpDate.Name = "dtpDate";
        this.dtpDate.Size = new System.Drawing.Size(293, 21);
        this.dtpDate.TabIndex = 4;
        //
        // lblNote
        //
        this.lblNote.AutoSize = true;
        this.lblNote.Location = new System.Drawing.Point(3, 74);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(49, 13);
        this.lblNote.TabIndex = 5;
        this.lblNote.Text = "Notatka:";
        //
        // txtNote
        //
        this.txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtNote.Location = new System.Drawing.Point(123, 71);
        this.txtNote.Name = "txtNote";
        this.txtNote.Size = new System.Drawing.Size(293, 21);
        this.txtNote.TabIndex = 6;
        //
        // btnOk
        //
        this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.btnOk.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnOk.Location = new System.Drawing.Point(306, 356);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new System.Drawing.Size(110, 27);
        this.btnOk.TabIndex = 7;
        this.btnOk.Text = "Wpłać";
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnCancel.Location = new System.Drawing.Point(196, 356);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(110, 27);
        this.btnCancel.TabIndex = 8;
        this.btnCancel.Text = "Anuluj";
        //
        // AddContributionForm
        //
        this.AcceptButton = this.btnOk;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(452, 395);
        this.Controls.Add(this.panel);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.btnCancel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "AddContributionForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Wpłata na cel oszczędnościowy";
        this.panel.ResumeLayout(false);
        this.panel.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel panel;
    private System.Windows.Forms.Label lblGoal;
    private System.Windows.Forms.Label lblGoalName;
    private System.Windows.Forms.Label lblAmount;
    private System.Windows.Forms.TextBox txtAmount;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.TextBox txtNote;
    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;
}
