namespace Zaaw_Prog_w2
{
    partial class InstanceEditorForm : Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            numPoptSize = new NumericUpDown();
            label2 = new Label();
            numPoptMaxValue = new NumericUpDown();
            label3 = new Label();
            numErrors = new NumericUpDown();
            btnGenerateInstance = new Button();
            dgvInstanceD = new DataGridView();
            ValueColumn = new DataGridViewTextBoxColumn();
            dgvOptimalInfo = new DataGridView();
            DescriptionColumn = new DataGridViewTextBoxColumn();
            ValueInfoColumn = new DataGridViewTextBoxColumn();
            btnNewEmptyInstance = new Button();
            btnSaveInstance = new Button();
            btnLoadInstance = new Button();
            saveFileDialogInstance = new SaveFileDialog();
            openFileDialogInstance = new OpenFileDialog();
            btnConfirmAndClose = new Button();
            ((System.ComponentModel.ISupportInitialize)numPoptSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPoptMaxValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numErrors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstanceD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOptimalInfo).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonFace;
            label1.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(16, 26);
            label1.Name = "label1";
            label1.Size = new Size(190, 26);
            label1.TabIndex = 0;
            label1.Text = "Rozmiar m (P opt.):";
            // 
            // numPoptSize
            // 
            numPoptSize.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            numPoptSize.Location = new Point(270, 12);
            numPoptSize.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPoptSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPoptSize.Name = "numPoptSize";
            numPoptSize.Size = new Size(150, 40);
            numPoptSize.TabIndex = 1;
            numPoptSize.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ButtonFace;
            label2.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(16, 82);
            label2.Name = "label2";
            label2.Size = new Size(256, 26);
            label2.TabIndex = 2;
            label2.Text = "Max wartość w m (P opt.):";
            // 
            // numPoptMaxValue
            // 
            numPoptMaxValue.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            numPoptMaxValue.Location = new Point(270, 68);
            numPoptMaxValue.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPoptMaxValue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPoptMaxValue.Name = "numPoptMaxValue";
            numPoptMaxValue.Size = new Size(150, 40);
            numPoptMaxValue.TabIndex = 3;
            numPoptMaxValue.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonFace;
            label3.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(16, 138);
            label3.Name = "label3";
            label3.Size = new Size(150, 26);
            label3.TabIndex = 4;
            label3.Text = "Liczba błędów:";
            // 
            // numErrors
            // 
            numErrors.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            numErrors.Location = new Point(270, 124);
            numErrors.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numErrors.Name = "numErrors";
            numErrors.Size = new Size(150, 40);
            numErrors.TabIndex = 5;
            // 
            // btnGenerateInstance
            // 
            btnGenerateInstance.BackColor = Color.DarkSeaGreen;
            btnGenerateInstance.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnGenerateInstance.ForeColor = Color.Black;
            btnGenerateInstance.Location = new Point(16, 182);
            btnGenerateInstance.Name = "btnGenerateInstance";
            btnGenerateInstance.Size = new Size(802, 50);
            btnGenerateInstance.TabIndex = 6;
            btnGenerateInstance.Text = "Generuj Instancję";
            btnGenerateInstance.UseVisualStyleBackColor = false;
            btnGenerateInstance.Click += btnGenerateInstance_Click;
            // 
            // dgvInstanceD
            // 
            dgvInstanceD.AllowUserToAddRows = false;
            dgvInstanceD.AllowUserToDeleteRows = false;
            dgvInstanceD.AllowUserToOrderColumns = true;
            dgvInstanceD.AllowUserToResizeColumns = false;
            dgvInstanceD.AllowUserToResizeRows = false;
            dgvInstanceD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInstanceD.BackgroundColor = SystemColors.ButtonFace;
            dgvInstanceD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstanceD.Columns.AddRange(new DataGridViewColumn[] { ValueColumn });
            dgvInstanceD.GridColor = SystemColors.MenuHighlight;
            dgvInstanceD.Location = new Point(16, 249);
            dgvInstanceD.MultiSelect = false;
            dgvInstanceD.Name = "dgvInstanceD";
            dgvInstanceD.ReadOnly = true;
            dgvInstanceD.RowHeadersWidth = 51;
            dgvInstanceD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInstanceD.Size = new Size(387, 188);
            dgvInstanceD.TabIndex = 9;
            dgvInstanceD.CellContentClick += dgvInstanceD_CellContentClick;
            // 
            // ValueColumn
            // 
            ValueColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.DarkSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            ValueColumn.DefaultCellStyle = dataGridViewCellStyle1;
            ValueColumn.HeaderText = "Wartość D";
            ValueColumn.MinimumWidth = 6;
            ValueColumn.Name = "ValueColumn";
            ValueColumn.ReadOnly = true;
            ValueColumn.Width = 334;
            // 
            // dgvOptimalInfo
            // 
            dgvOptimalInfo.AllowUserToAddRows = false;
            dgvOptimalInfo.AllowUserToDeleteRows = false;
            dgvOptimalInfo.AllowUserToOrderColumns = true;
            dgvOptimalInfo.AllowUserToResizeColumns = false;
            dgvOptimalInfo.AllowUserToResizeRows = false;
            dgvOptimalInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOptimalInfo.BackgroundColor = SystemColors.ButtonFace;
            dgvOptimalInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOptimalInfo.Columns.AddRange(new DataGridViewColumn[] { DescriptionColumn, ValueInfoColumn });
            dgvOptimalInfo.GridColor = SystemColors.HighlightText;
            dgvOptimalInfo.Location = new Point(431, 249);
            dgvOptimalInfo.MultiSelect = false;
            dgvOptimalInfo.Name = "dgvOptimalInfo";
            dgvOptimalInfo.ReadOnly = true;
            dgvOptimalInfo.RowHeadersWidth = 51;
            dgvOptimalInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOptimalInfo.Size = new Size(387, 188);
            dgvOptimalInfo.TabIndex = 10;
            // 
            // DescriptionColumn
            // 
            dataGridViewCellStyle2.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.DarkSeaGreen;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            DescriptionColumn.DefaultCellStyle = dataGridViewCellStyle2;
            DescriptionColumn.HeaderText = "Opis";
            DescriptionColumn.MinimumWidth = 6;
            DescriptionColumn.Name = "DescriptionColumn";
            DescriptionColumn.ReadOnly = true;
            // 
            // ValueInfoColumn
            // 
            ValueInfoColumn.HeaderText = "Wartość / Szczegóły";
            ValueInfoColumn.MinimumWidth = 6;
            ValueInfoColumn.Name = "ValueInfoColumn";
            ValueInfoColumn.ReadOnly = true;
            // 
            // btnNewEmptyInstance
            // 
            btnNewEmptyInstance.BackColor = Color.LightSlateGray;
            btnNewEmptyInstance.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnNewEmptyInstance.Location = new Point(431, 120);
            btnNewEmptyInstance.Name = "btnNewEmptyInstance";
            btnNewEmptyInstance.Size = new Size(387, 47);
            btnNewEmptyInstance.TabIndex = 11;
            btnNewEmptyInstance.Text = "Nowa pusta";
            btnNewEmptyInstance.UseVisualStyleBackColor = false;
            btnNewEmptyInstance.Click += btnNewEmptyInstance_Click;
            // 
            // btnSaveInstance
            // 
            btnSaveInstance.BackColor = Color.LightSlateGray;
            btnSaveInstance.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnSaveInstance.Location = new Point(431, 65);
            btnSaveInstance.Name = "btnSaveInstance";
            btnSaveInstance.Size = new Size(387, 49);
            btnSaveInstance.TabIndex = 14;
            btnSaveInstance.Text = "Zapisz do pliku";
            btnSaveInstance.UseVisualStyleBackColor = false;
            btnSaveInstance.Click += btnSaveInstance_Click;
            // 
            // btnLoadInstance
            // 
            btnLoadInstance.BackColor = Color.LightSlateGray;
            btnLoadInstance.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnLoadInstance.Location = new Point(431, 12);
            btnLoadInstance.Name = "btnLoadInstance";
            btnLoadInstance.Size = new Size(387, 47);
            btnLoadInstance.TabIndex = 15;
            btnLoadInstance.Text = "Wczytaj z pliku";
            btnLoadInstance.UseVisualStyleBackColor = false;
            btnLoadInstance.Click += btnLoadInstance_Click;
            // 
            // saveFileDialogInstance
            // 
            saveFileDialogInstance.FileOk += saveFileDialog1_FileOk;
            // 
            // openFileDialogInstance
            // 
            openFileDialogInstance.FileName = "openFileDialog1";
            // 
            // btnConfirmAndClose
            // 
            btnConfirmAndClose.BackColor = Color.DarkSeaGreen;
            btnConfirmAndClose.Font = new Font("Yu Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btnConfirmAndClose.Location = new Point(16, 443);
            btnConfirmAndClose.Name = "btnConfirmAndClose";
            btnConfirmAndClose.Size = new Size(807, 65);
            btnConfirmAndClose.TabIndex = 16;
            btnConfirmAndClose.Text = "Zatwierdź i Zamknij";
            btnConfirmAndClose.UseVisualStyleBackColor = false;
            btnConfirmAndClose.Click += btnConfirmAndClose_Click;
            // 
            // InstanceEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(835, 523);
            Controls.Add(btnConfirmAndClose);
            Controls.Add(btnLoadInstance);
            Controls.Add(btnSaveInstance);
            Controls.Add(btnNewEmptyInstance);
            Controls.Add(dgvOptimalInfo);
            Controls.Add(dgvInstanceD);
            Controls.Add(btnGenerateInstance);
            Controls.Add(numErrors);
            Controls.Add(label3);
            Controls.Add(numPoptMaxValue);
            Controls.Add(label2);
            Controls.Add(numPoptSize);
            Controls.Add(label1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "InstanceEditorForm";
            Text = "Form1";
            Load += InstanceEditorForm_Load;
            ((System.ComponentModel.ISupportInitialize)numPoptSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPoptMaxValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)numErrors).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInstanceD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOptimalInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numPoptSize;
        private Label label2;
        private NumericUpDown numPoptMaxValue;
        private Label label3;
        private NumericUpDown numErrors;
        private Button btnGenerateInstance;
        private DataGridView dgvInstanceD;
        private DataGridView dgvOptimalInfo;
        private DataGridViewTextBoxColumn DescriptionColumn;
        private DataGridViewTextBoxColumn ValueInfoColumn;
        private Button btnNewEmptyInstance;
        private Button btnSaveInstance;
        private Button btnLoadInstance;
        private SaveFileDialog saveFileDialogInstance;
        private OpenFileDialog openFileDialogInstance;
        private Button btnConfirmAndClose;
        private DataGridViewTextBoxColumn ValueColumn;
    }
}
