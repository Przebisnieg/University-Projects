namespace Zaaw_Prog_w2
{
    partial class ManualInstanceEntryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblD = new Label();
            lblP = new Label();
            lblM = new Label();
            txtDValues = new TextBox();
            txtPOptValues = new TextBox();
            numMOptKnown = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblD
            // 
            lblD.AutoSize = true;
            lblD.Font = new Font("Yu Gothic", 12F);
            lblD.Location = new Point(12, 45);
            lblD.Name = "lblD";
            lblD.Size = new Size(86, 26);
            lblD.TabIndex = 0;
            lblD.Text = "Zbiór D:";
            // 
            // lblP
            // 
            lblP.AutoSize = true;
            lblP.Font = new Font("Yu Gothic", 12F);
            lblP.Location = new Point(14, 199);
            lblP.Name = "lblP";
            lblP.Size = new Size(84, 26);
            lblP.TabIndex = 1;
            lblP.Text = "Zbiór P:";
            // 
            // lblM
            // 
            lblM.AutoSize = true;
            lblM.Font = new Font("Yu Gothic", 12F);
            lblM.Location = new Point(14, 301);
            lblM.Name = "lblM";
            lblM.Size = new Size(76, 26);
            lblM.TabIndex = 2;
            lblM.Text = "M_opt:";
            // 
            // txtDValues
            // 
            txtDValues.BackColor = SystemColors.Menu;
            txtDValues.Font = new Font("Yu Gothic", 12F);
            txtDValues.Location = new Point(104, 12);
            txtDValues.Multiline = true;
            txtDValues.Name = "txtDValues";
            txtDValues.ScrollBars = ScrollBars.Vertical;
            txtDValues.Size = new Size(366, 114);
            txtDValues.TabIndex = 4;
            // 
            // txtPOptValues
            // 
            txtPOptValues.BackColor = SystemColors.Menu;
            txtPOptValues.Font = new Font("Yu Gothic", 12F);
            txtPOptValues.Location = new Point(104, 149);
            txtPOptValues.Multiline = true;
            txtPOptValues.Name = "txtPOptValues";
            txtPOptValues.ScrollBars = ScrollBars.Vertical;
            txtPOptValues.Size = new Size(366, 114);
            txtPOptValues.TabIndex = 5;
            // 
            // numMOptKnown
            // 
            numMOptKnown.BackColor = SystemColors.Menu;
            numMOptKnown.Font = new Font("Yu Gothic", 12F);
            numMOptKnown.Location = new Point(104, 287);
            numMOptKnown.Name = "numMOptKnown";
            numMOptKnown.Size = new Size(366, 40);
            numMOptKnown.TabIndex = 6;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.DarkSeaGreen;
            btnOk.Font = new Font("Yu Gothic", 12F);
            btnOk.Location = new Point(14, 359);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(216, 64);
            btnOk.TabIndex = 8;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.SlateGray;
            btnCancel.Font = new Font("Yu Gothic", 12F);
            btnCancel.Location = new Point(254, 359);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(216, 64);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "ANULUJ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // ManualInstanceEntryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 435);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(numMOptKnown);
            Controls.Add(txtPOptValues);
            Controls.Add(txtDValues);
            Controls.Add(lblM);
            Controls.Add(lblP);
            Controls.Add(lblD);
            Name = "ManualInstanceEntryForm";
            Text = "ManualInstanceEntryForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblD;
        private Label lblP;
        private Label lblM;
        private TextBox txtDValues;
        private TextBox txtPOptValues;
        private TextBox numMOptKnown;
        private Button btnOk;
        private Button btnCancel;
    }
}