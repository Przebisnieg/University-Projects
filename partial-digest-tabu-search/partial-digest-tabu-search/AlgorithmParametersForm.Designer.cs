namespace Zaaw_Prog_w2
{
    partial class AlgorithmParametersForm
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
            lblTabuSizeInfo = new Label();
            txtTabuListSize = new TextBox();
            lblMaxIterationsInfo = new Label();
            txtMaxIterations = new TextBox();
            progressBarAlgorithm = new ProgressBar();
            lblProgressStatus = new Label();
            btnStartAlgorithm = new Button();
            btnStopAlgorithm = new Button();
            btnCancelClose = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            label1 = new Label();
            txtIteracjeBezPoprawy = new TextBox();
            chkWłączStopBezPoprawy = new CheckBox();
            chkEnableRestarts = new CheckBox();
            txtRestartThreshold = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblTabuSizeInfo
            // 
            lblTabuSizeInfo.AutoSize = true;
            lblTabuSizeInfo.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblTabuSizeInfo.Location = new Point(12, 26);
            lblTabuSizeInfo.Name = "lblTabuSizeInfo";
            lblTabuSizeInfo.Size = new Size(186, 26);
            lblTabuSizeInfo.TabIndex = 0;
            lblTabuSizeInfo.Text = "Rozmiar listy Tabu:";
            // 
            // txtTabuListSize
            // 
            txtTabuListSize.Font = new Font("Yu Gothic", 12F);
            txtTabuListSize.Location = new Point(365, 12);
            txtTabuListSize.Name = "txtTabuListSize";
            txtTabuListSize.Size = new Size(108, 40);
            txtTabuListSize.TabIndex = 1;
            txtTabuListSize.Text = "20";
            txtTabuListSize.TextChanged += txtTabuListSize_TextChanged;
            // 
            // lblMaxIterationsInfo
            // 
            lblMaxIterationsInfo.AutoSize = true;
            lblMaxIterationsInfo.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblMaxIterationsInfo.Location = new Point(12, 75);
            lblMaxIterationsInfo.Name = "lblMaxIterationsInfo";
            lblMaxIterationsInfo.Size = new Size(125, 26);
            lblMaxIterationsInfo.TabIndex = 2;
            lblMaxIterationsInfo.Text = "Max iteracji:";
            // 
            // txtMaxIterations
            // 
            txtMaxIterations.Font = new Font("Yu Gothic", 12F);
            txtMaxIterations.Location = new Point(365, 61);
            txtMaxIterations.Name = "txtMaxIterations";
            txtMaxIterations.Size = new Size(108, 40);
            txtMaxIterations.TabIndex = 3;
            txtMaxIterations.Text = "20000";
            // 
            // progressBarAlgorithm
            // 
            progressBarAlgorithm.ForeColor = Color.DarkSeaGreen;
            progressBarAlgorithm.Location = new Point(12, 371);
            progressBarAlgorithm.Name = "progressBarAlgorithm";
            progressBarAlgorithm.Size = new Size(937, 29);
            progressBarAlgorithm.TabIndex = 4;
            // 
            // lblProgressStatus
            // 
            lblProgressStatus.AutoSize = true;
            lblProgressStatus.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblProgressStatus.Location = new Point(12, 332);
            lblProgressStatus.Name = "lblProgressStatus";
            lblProgressStatus.Size = new Size(169, 26);
            lblProgressStatus.TabIndex = 5;
            lblProgressStatus.Text = "Status: Oczekuje";
            // 
            // btnStartAlgorithm
            // 
            btnStartAlgorithm.BackColor = Color.DarkSeaGreen;
            btnStartAlgorithm.Font = new Font("Yu Gothic", 12F);
            btnStartAlgorithm.Location = new Point(12, 247);
            btnStartAlgorithm.Name = "btnStartAlgorithm";
            btnStartAlgorithm.Size = new Size(310, 71);
            btnStartAlgorithm.TabIndex = 6;
            btnStartAlgorithm.Text = "START";
            btnStartAlgorithm.UseVisualStyleBackColor = false;
            btnStartAlgorithm.Click += btnStartAlgorithm_Click;
            // 
            // btnStopAlgorithm
            // 
            btnStopAlgorithm.BackColor = Color.DarkSeaGreen;
            btnStopAlgorithm.Enabled = false;
            btnStopAlgorithm.Font = new Font("Yu Gothic", 12F);
            btnStopAlgorithm.Location = new Point(328, 247);
            btnStopAlgorithm.Name = "btnStopAlgorithm";
            btnStopAlgorithm.Size = new Size(310, 71);
            btnStopAlgorithm.TabIndex = 7;
            btnStopAlgorithm.Text = "STOP";
            btnStopAlgorithm.UseVisualStyleBackColor = false;
            btnStopAlgorithm.Click += btnStopAlgorithm_Click;
            // 
            // btnCancelClose
            // 
            btnCancelClose.BackColor = Color.SlateGray;
            btnCancelClose.Font = new Font("Yu Gothic", 12F);
            btnCancelClose.Location = new Point(644, 247);
            btnCancelClose.Name = "btnCancelClose";
            btnCancelClose.Size = new Size(310, 71);
            btnCancelClose.TabIndex = 8;
            btnCancelClose.Text = "Zamknij";
            btnCancelClose.UseVisualStyleBackColor = false;
            btnCancelClose.Click += btnCancelClose_Click;
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.WorkerSupportsCancellation = true;
            backgroundWorker1.DoWork += TsWorker_DoWork;
            backgroundWorker1.ProgressChanged += TsWorker_ProgressChanged;
            backgroundWorker1.RunWorkerCompleted += TsWorker_RunWorkerCompleted;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.Location = new Point(12, 121);
            label1.Name = "label1";
            label1.Size = new Size(297, 26);
            label1.TabIndex = 9;
            label1.Text = "Iteracje bez poprawy do stopu:";
            // 
            // txtIteracjeBezPoprawy
            // 
            txtIteracjeBezPoprawy.Font = new Font("Yu Gothic", 12F);
            txtIteracjeBezPoprawy.Location = new Point(365, 107);
            txtIteracjeBezPoprawy.Name = "txtIteracjeBezPoprawy";
            txtIteracjeBezPoprawy.Size = new Size(108, 40);
            txtIteracjeBezPoprawy.TabIndex = 10;
            txtIteracjeBezPoprawy.Text = "10000";
            // 
            // chkWłączStopBezPoprawy
            // 
            chkWłączStopBezPoprawy.AutoSize = true;
            chkWłączStopBezPoprawy.Checked = true;
            chkWłączStopBezPoprawy.CheckState = CheckState.Checked;
            chkWłączStopBezPoprawy.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkWłączStopBezPoprawy.Location = new Point(479, 117);
            chkWłączStopBezPoprawy.Name = "chkWłączStopBezPoprawy";
            chkWłączStopBezPoprawy.Size = new Size(322, 30);
            chkWłączStopBezPoprawy.TabIndex = 11;
            chkWłączStopBezPoprawy.Text = "Włącz stop przy braku poprawy";
            chkWłączStopBezPoprawy.UseVisualStyleBackColor = true;
            chkWłączStopBezPoprawy.CheckedChanged += chkWłączStopBezPoprawy_CheckedChanged;
            // 
            // chkEnableRestarts
            // 
            chkEnableRestarts.AutoSize = true;
            chkEnableRestarts.Checked = true;
            chkEnableRestarts.CheckState = CheckState.Checked;
            chkEnableRestarts.Font = new Font("Yu Gothic", 12F);
            chkEnableRestarts.Location = new Point(479, 163);
            chkEnableRestarts.Name = "chkEnableRestarts";
            chkEnableRestarts.Size = new Size(164, 30);
            chkEnableRestarts.TabIndex = 12;
            chkEnableRestarts.Text = "Włącz restarty";
            chkEnableRestarts.UseVisualStyleBackColor = true;
            chkEnableRestarts.CheckedChanged += chkEnableRestarts_CheckedChanged;
            // 
            // txtRestartThreshold
            // 
            txtRestartThreshold.Font = new Font("Yu Gothic", 12F);
            txtRestartThreshold.Location = new Point(365, 153);
            txtRestartThreshold.Name = "txtRestartThreshold";
            txtRestartThreshold.Size = new Size(108, 40);
            txtRestartThreshold.TabIndex = 13;
            txtRestartThreshold.Text = "1000";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 12F);
            label2.Location = new Point(12, 167);
            label2.Name = "label2";
            label2.Size = new Size(317, 26);
            label2.TabIndex = 14;
            label2.Text = "Iteracje bez poprawy do restartu:";
            // 
            // AlgorithmParametersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(961, 412);
            Controls.Add(label2);
            Controls.Add(txtRestartThreshold);
            Controls.Add(chkEnableRestarts);
            Controls.Add(chkWłączStopBezPoprawy);
            Controls.Add(txtIteracjeBezPoprawy);
            Controls.Add(label1);
            Controls.Add(btnCancelClose);
            Controls.Add(btnStopAlgorithm);
            Controls.Add(btnStartAlgorithm);
            Controls.Add(lblProgressStatus);
            Controls.Add(progressBarAlgorithm);
            Controls.Add(txtMaxIterations);
            Controls.Add(lblMaxIterationsInfo);
            Controls.Add(txtTabuListSize);
            Controls.Add(lblTabuSizeInfo);
            Name = "AlgorithmParametersForm";
            Text = "AlgorithmParametersForm";
            FormClosing += AlgorithmParametersForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTabuSizeInfo;
        private TextBox txtTabuListSize;
        private Label lblMaxIterationsInfo;
        private TextBox txtMaxIterations;
        private ProgressBar progressBarAlgorithm;
        private Label lblProgressStatus;
        private Button btnStartAlgorithm;
        private Button btnStopAlgorithm;
        private Button btnCancelClose;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label1;
        private TextBox txtIteracjeBezPoprawy;
        private CheckBox chkWłączStopBezPoprawy;
        private CheckBox chkEnableRestarts;
        private TextBox txtRestartThreshold;
        private Label label2;
    }
}