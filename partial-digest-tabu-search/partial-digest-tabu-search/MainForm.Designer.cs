namespace Zaaw_Prog_w2
{
    partial class MainForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            btnManageInstance = new Button();
            btnSetAlgorithmParameters = new Button();
            lblStatusInfo = new Label();
            dgvMainInstanceD = new DataGridView();
            MainDValueColumn = new DataGridViewTextBoxColumn();
            dgvMainOptimalInfo = new DataGridView();
            MainValueInfoColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvMainInstanceD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMainOptimalInfo).BeginInit();
            SuspendLayout();
            // 
            // btnManageInstance
            // 
            btnManageInstance.BackColor = Color.DarkSeaGreen;
            btnManageInstance.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnManageInstance.Location = new Point(10, 21);
            btnManageInstance.Name = "btnManageInstance";
            btnManageInstance.Size = new Size(473, 95);
            btnManageInstance.TabIndex = 0;
            btnManageInstance.Text = "Zarządzaj Instancją";
            btnManageInstance.UseVisualStyleBackColor = false;
            btnManageInstance.Click += btnManageInstance_Click;
            // 
            // btnSetAlgorithmParameters
            // 
            btnSetAlgorithmParameters.BackColor = Color.LightSlateGray;
            btnSetAlgorithmParameters.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnSetAlgorithmParameters.Location = new Point(489, 21);
            btnSetAlgorithmParameters.Name = "btnSetAlgorithmParameters";
            btnSetAlgorithmParameters.Size = new Size(473, 95);
            btnSetAlgorithmParameters.TabIndex = 1;
            btnSetAlgorithmParameters.Text = "Ustaw Parametry Algorytmu";
            btnSetAlgorithmParameters.UseVisualStyleBackColor = false;
            btnSetAlgorithmParameters.Click += btnSetAlgorithmParameters_Click;
            // 
            // lblStatusInfo
            // 
            lblStatusInfo.AutoSize = true;
            lblStatusInfo.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblStatusInfo.Location = new Point(12, 122);
            lblStatusInfo.Name = "lblStatusInfo";
            lblStatusInfo.Size = new Size(265, 26);
            lblStatusInfo.TabIndex = 2;
            lblStatusInfo.Text = "Brak załadowanej instancji.";
            // 
            // dgvMainInstanceD
            // 
            dgvMainInstanceD.AllowUserToAddRows = false;
            dgvMainInstanceD.AllowUserToDeleteRows = false;
            dgvMainInstanceD.BackgroundColor = SystemColors.ButtonFace;
            dgvMainInstanceD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMainInstanceD.Columns.AddRange(new DataGridViewColumn[] { MainDValueColumn });
            dgvMainInstanceD.Location = new Point(12, 154);
            dgvMainInstanceD.Name = "dgvMainInstanceD";
            dgvMainInstanceD.ReadOnly = true;
            dgvMainInstanceD.RowHeadersWidth = 51;
            dgvMainInstanceD.Size = new Size(225, 188);
            dgvMainInstanceD.TabIndex = 3;
            // 
            // MainDValueColumn
            // 
            MainDValueColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.DarkSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            MainDValueColumn.DefaultCellStyle = dataGridViewCellStyle1;
            MainDValueColumn.HeaderText = "Wartość D";
            MainDValueColumn.MinimumWidth = 6;
            MainDValueColumn.Name = "MainDValueColumn";
            MainDValueColumn.ReadOnly = true;
            // 
            // dgvMainOptimalInfo
            // 
            dgvMainOptimalInfo.AllowUserToAddRows = false;
            dgvMainOptimalInfo.AllowUserToDeleteRows = false;
            dgvMainOptimalInfo.BackgroundColor = SystemColors.ButtonFace;
            dgvMainOptimalInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMainOptimalInfo.Columns.AddRange(new DataGridViewColumn[] { MainValueInfoColumn });
            dgvMainOptimalInfo.Location = new Point(258, 154);
            dgvMainOptimalInfo.Name = "dgvMainOptimalInfo";
            dgvMainOptimalInfo.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvMainOptimalInfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvMainOptimalInfo.RowHeadersWidth = 51;
            dgvMainOptimalInfo.Size = new Size(225, 188);
            dgvMainOptimalInfo.TabIndex = 4;
            // 
            // MainValueInfoColumn
            // 
            MainValueInfoColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.DarkSeaGreen;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            MainValueInfoColumn.DefaultCellStyle = dataGridViewCellStyle2;
            MainValueInfoColumn.HeaderText = "Wartość / Szczegóły";
            MainValueInfoColumn.MinimumWidth = 6;
            MainValueInfoColumn.Name = "MainValueInfoColumn";
            MainValueInfoColumn.ReadOnly = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 357);
            Controls.Add(dgvMainOptimalInfo);
            Controls.Add(dgvMainInstanceD);
            Controls.Add(lblStatusInfo);
            Controls.Add(btnSetAlgorithmParameters);
            Controls.Add(btnManageInstance);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)dgvMainInstanceD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMainOptimalInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnManageInstance;
        private Button btnSetAlgorithmParameters;
        private Label lblStatusInfo;
        private DataGridView dgvMainInstanceD;
        private DataGridView dgvMainOptimalInfo;
        private DataGridViewTextBoxColumn MainDValueColumn;
        private DataGridViewTextBoxColumn MainValueInfoColumn;
    }
}