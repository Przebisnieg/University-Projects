namespace Zaaw_Prog_w2
{
    partial class ResultsForm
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
            txtResultsDisplay = new TextBox();
            btnClose = new Button();
            btnSaveResults = new Button();
            SuspendLayout();
            // 
            // txtResultsDisplay
            // 
            txtResultsDisplay.Font = new Font("Yu Gothic", 12F);
            txtResultsDisplay.Location = new Point(22, 12);
            txtResultsDisplay.Multiline = true;
            txtResultsDisplay.Name = "txtResultsDisplay";
            txtResultsDisplay.ReadOnly = true;
            txtResultsDisplay.ScrollBars = ScrollBars.Vertical;
            txtResultsDisplay.Size = new Size(746, 264);
            txtResultsDisplay.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.SlateGray;
            btnClose.Font = new Font("Yu Gothic", 12F);
            btnClose.Location = new Point(22, 294);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(370, 67);
            btnClose.TabIndex = 1;
            btnClose.Text = "Zamknij";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnSaveResults
            // 
            btnSaveResults.BackColor = Color.DarkSeaGreen;
            btnSaveResults.Font = new Font("Yu Gothic", 12F);
            btnSaveResults.Location = new Point(398, 294);
            btnSaveResults.Name = "btnSaveResults";
            btnSaveResults.Size = new Size(370, 67);
            btnSaveResults.TabIndex = 2;
            btnSaveResults.Text = "Zapisz wyniki";
            btnSaveResults.UseVisualStyleBackColor = false;
            btnSaveResults.Click += btnSaveResults_Click;
            // 
            // ResultsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 379);
            Controls.Add(btnSaveResults);
            Controls.Add(btnClose);
            Controls.Add(txtResultsDisplay);
            Name = "ResultsForm";
            Text = "ResultForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtResultsDisplay;
        private Button btnClose;
        private Button btnSaveResults;
    }
}