using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT1_MIDTERM
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpPrelim;
        private GroupBox grpMidterm;
        private GroupBox grpFinals;

        private Button btnCompute;
        private Button btnClear;
        private Button btnExit;

        private TextBox txtPrelimTotal;
        private TextBox txtMidtermTotal;
        private TextBox txtFinalsTotal;
        private TextBox txtFinalGrade;

        private Label lblPrelimTotal;
        private Label lblMidtermTotal;
        private Label lblFinalsTotal;
        private Label lblFinalGrade;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpPrelim = new System.Windows.Forms.GroupBox();
            this.grpMidterm = new System.Windows.Forms.GroupBox();
            this.grpFinals = new System.Windows.Forms.GroupBox();
            this.btnCompute = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtPrelimTotal = new System.Windows.Forms.TextBox();
            this.txtMidtermTotal = new System.Windows.Forms.TextBox();
            this.txtFinalsTotal = new System.Windows.Forms.TextBox();
            this.txtFinalGrade = new System.Windows.Forms.TextBox();
            this.lblPrelimTotal = new System.Windows.Forms.Label();
            this.lblMidtermTotal = new System.Windows.Forms.Label();
            this.lblFinalsTotal = new System.Windows.Forms.Label();
            this.lblFinalGrade = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // grpPrelim
            // 
            this.grpPrelim.Location = new System.Drawing.Point(12, 12);
            this.grpPrelim.Name = "grpPrelim";
            this.grpPrelim.Size = new System.Drawing.Size(760, 249);
            this.grpPrelim.TabIndex = 0;
            this.grpPrelim.TabStop = false;
            this.grpPrelim.Text = "PRELIM";
            // 
            // grpMidterm
            // 
            this.grpMidterm.Location = new System.Drawing.Point(12, 267);
            this.grpMidterm.Name = "grpMidterm";
            this.grpMidterm.Size = new System.Drawing.Size(760, 249);
            this.grpMidterm.TabIndex = 1;
            this.grpMidterm.TabStop = false;
            this.grpMidterm.Text = "MIDTERM";
            // 
            // grpFinals
            // 
            this.grpFinals.Location = new System.Drawing.Point(12, 522);
            this.grpFinals.Name = "grpFinals";
            this.grpFinals.Size = new System.Drawing.Size(760, 249);
            this.grpFinals.TabIndex = 2;
            this.grpFinals.TabStop = false;
            this.grpFinals.Text = "FINALS";
            // 
            // btnCompute
            // 
            this.btnCompute.Location = new System.Drawing.Point(940, 88);
            this.btnCompute.Name = "btnCompute";
            this.btnCompute.Size = new System.Drawing.Size(90, 30);
            this.btnCompute.TabIndex = 10;
            this.btnCompute.Text = "Compute";
            this.btnCompute.UseVisualStyleBackColor = true;
            this.btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(1036, 88);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 30);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(1132, 88);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 30);
            this.btnExit.TabIndex = 12;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtPrelimTotal
            // 
            this.txtPrelimTotal.Location = new System.Drawing.Point(984, 138);
            this.txtPrelimTotal.Name = "txtPrelimTotal";
            this.txtPrelimTotal.ReadOnly = true;
            this.txtPrelimTotal.Size = new System.Drawing.Size(90, 20);
            this.txtPrelimTotal.TabIndex = 14;
            // 
            // txtMidtermTotal
            // 
            this.txtMidtermTotal.Location = new System.Drawing.Point(1164, 138);
            this.txtMidtermTotal.Name = "txtMidtermTotal";
            this.txtMidtermTotal.ReadOnly = true;
            this.txtMidtermTotal.Size = new System.Drawing.Size(90, 20);
            this.txtMidtermTotal.TabIndex = 16;
            // 
            // txtFinalsTotal
            // 
            this.txtFinalsTotal.Location = new System.Drawing.Point(984, 168);
            this.txtFinalsTotal.Name = "txtFinalsTotal";
            this.txtFinalsTotal.ReadOnly = true;
            this.txtFinalsTotal.Size = new System.Drawing.Size(90, 20);
            this.txtFinalsTotal.TabIndex = 18;
            // 
            // txtFinalGrade
            // 
            this.txtFinalGrade.Location = new System.Drawing.Point(1164, 168);
            this.txtFinalGrade.Name = "txtFinalGrade";
            this.txtFinalGrade.ReadOnly = true;
            this.txtFinalGrade.Size = new System.Drawing.Size(90, 20);
            this.txtFinalGrade.TabIndex = 20;
            // 
            // lblPrelimTotal
            // 
            this.lblPrelimTotal.Location = new System.Drawing.Point(904, 138);
            this.lblPrelimTotal.Name = "lblPrelimTotal";
            this.lblPrelimTotal.Size = new System.Drawing.Size(80, 23);
            this.lblPrelimTotal.TabIndex = 13;
            this.lblPrelimTotal.Text = "Prelim:";
            // 
            // lblMidtermTotal
            // 
            this.lblMidtermTotal.Location = new System.Drawing.Point(1084, 138);
            this.lblMidtermTotal.Name = "lblMidtermTotal";
            this.lblMidtermTotal.Size = new System.Drawing.Size(80, 23);
            this.lblMidtermTotal.TabIndex = 15;
            this.lblMidtermTotal.Text = "Midterm:";
            // 
            // lblFinalsTotal
            // 
            this.lblFinalsTotal.Location = new System.Drawing.Point(904, 168);
            this.lblFinalsTotal.Name = "lblFinalsTotal";
            this.lblFinalsTotal.Size = new System.Drawing.Size(80, 23);
            this.lblFinalsTotal.TabIndex = 17;
            this.lblFinalsTotal.Text = "Finals:";
            // 
            // lblFinalGrade
            // 
            this.lblFinalGrade.Location = new System.Drawing.Point(1084, 168);
            this.lblFinalGrade.Name = "lblFinalGrade";
            this.lblFinalGrade.Size = new System.Drawing.Size(80, 23);
            this.lblFinalGrade.TabIndex = 19;
            this.lblFinalGrade.Text = "Final Grade:";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1338, 779);
            this.Controls.Add(this.grpMidterm);
            this.Controls.Add(this.grpPrelim);
            this.Controls.Add(this.grpFinals);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblPrelimTotal);
            this.Controls.Add(this.txtPrelimTotal);
            this.Controls.Add(this.lblMidtermTotal);
            this.Controls.Add(this.txtMidtermTotal);
            this.Controls.Add(this.lblFinalsTotal);
            this.Controls.Add(this.txtFinalsTotal);
            this.Controls.Add(this.lblFinalGrade);
            this.Controls.Add(this.txtFinalGrade);
            this.Name = "Form1";
            this.Text = "Grading System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

