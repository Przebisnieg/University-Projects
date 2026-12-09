using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;


namespace Zaaw_Prog_w2
{
    public partial class InstanceEditorForm : Form
    {
        private InstancePDP _currentInstance;
        private InstanceGeneratorPDP _instanceGenerator = new InstanceGeneratorPDP();
        private bool _isDgvUpdating = false;

        public InstanceEditorForm(InstancePDP existingInstance = null)
        {
            InitializeComponent();

            if (dgvInstanceD.Columns["ValueColumn"] != null)
            {
                dgvInstanceD.Columns["ValueColumn"].ReadOnly = false;
            }
            else if (dgvInstanceD.Columns.Count > 0)
            {
                dgvInstanceD.Columns[0].ReadOnly = false;
            }

            if (existingInstance != null)
            {
                _currentInstance = existingInstance;
            }
        }

        private void InstanceEditorForm_Load(object sender, EventArgs e)
        {
            if (_currentInstance != null)
            {
                DisplayInstanceData();
            }
            else
            {

                _currentInstance = InstancePDP.CreateEmptyForUserFill(); 
                DisplayInstanceData();
            }

            saveFileDialogInstance.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
            saveFileDialogInstance.DefaultExt = "txt";
            saveFileDialogInstance.Title = "Zapisz instancjê PDP";

            openFileDialogInstance.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
            openFileDialogInstance.DefaultExt = "txt";
            openFileDialogInstance.Title = "Wczytaj instancjê PDP";
        }

        public InstancePDP GetInstance()
        {
            return _currentInstance; //aktualna
        }

        private void btnGenerateInstance_Click(object sender, EventArgs e)
        {
            try
            {
                int mTarget = (int)numPoptSize.Value;
                int maxValue = (int)numPoptMaxValue.Value;
                int errors = (int)numErrors.Value;

                _currentInstance = _instanceGenerator.GenerateInstance(mTarget, maxValue, errors);
                DisplayInstanceData(); //refresh
            }
            catch (ArgumentException argEx) { MessageBox.Show($"B³¹d parametrów: {argEx.Message}", "B³¹d danych", MessageBoxButtons.OK, MessageBoxIcon.Warning); ClearDataDisplaysOnError("B³¹d parametrów generatora"); }
            catch (InvalidOperationException opEx) { MessageBox.Show($"B³¹d operacji: {opEx.Message}", "B³¹d generowania", MessageBoxButtons.OK, MessageBoxIcon.Error); ClearDataDisplaysOnError("B³¹d operacji generatora"); }
            catch (Exception ex) { MessageBox.Show($"B³¹d: {ex.Message}", "B³¹d ", MessageBoxButtons.OK, MessageBoxIcon.Error); ClearDataDisplaysOnError("Nieoczekiwany b³¹d"); }
        }

        private void ClearDataDisplaysOnError(string errorMessageForOptimalInfo)
        {
            _isDgvUpdating = true;
            dgvInstanceD.Rows.Clear();
            dgvOptimalInfo.Rows.Clear();
            dgvOptimalInfo.Rows.Add("Informacje o P_opt", errorMessageForOptimalInfo);
            _isDgvUpdating = false;
        }

        private void DisplayInstanceData()
        {
            _isDgvUpdating = true; //

            dgvInstanceD.Rows.Clear();
            if (_currentInstance != null && _currentInstance.D != null)
            {
                _currentInstance.SortD();
                dgvInstanceD.SuspendLayout();
                foreach (int val in _currentInstance.D)//wartosci w dgv
                {
                    dgvInstanceD.Rows.Add(new object[] { val });
                }
                dgvInstanceD.ResumeLayout();
            }

            dgvOptimalInfo.Rows.Clear();
            if (_currentInstance != null)
            {
                dgvOptimalInfo.SuspendLayout();
                string mOptSourceSize = _currentInstance.M_OptimalOrKnownSourceSize > 0 ? _currentInstance.M_OptimalOrKnownSourceSize.ToString() : "N/A (rêczna/zmodyf.)";
                dgvOptimalInfo.Rows.Add("Rozmiar P_opt Ÿród³owego (m)", mOptSourceSize);

                if (_currentInstance.P_OptimalOrKnownSource != null && _currentInstance.P_OptimalOrKnownSource.Any())
                {
                    dgvOptimalInfo.Rows.Add("P_opt Ÿród³owe (punkty):", $"(³¹cznie {_currentInstance.P_OptimalOrKnownSource.Count})");
                    foreach (int p_val in _currentInstance.P_OptimalOrKnownSource.OrderBy(p => p))
                    {
                        dgvOptimalInfo.Rows.Add("  - Punkt P", p_val.ToString());
                    }
                }
                else
                {
                    dgvOptimalInfo.Rows.Add("P_opt Ÿród³owe (punkty)", "- brak / rêczna lub zmodyf. -");
                }

                string mEstimated = _currentInstance.M_EstimatedOptimalAfterErrors != -1 ? _currentInstance.M_EstimatedOptimalAfterErrors.ToString() : "N/A (rêczna lub zmodyf.)";
                if (_currentInstance.M_OptimalOrKnownSourceSize == 0 && _currentInstance.M_EstimatedOptimalAfterErrors == -1) mEstimated = "- nieoszacowane / dane rêczne -";
                dgvOptimalInfo.Rows.Add("Oszac. m dla D po b³êdach", mEstimated);
                dgvOptimalInfo.ResumeLayout();
            }
            else
            {
                dgvOptimalInfo.Rows.Add("Informacje o P_opt", "Brak danych");
            }
            _isDgvUpdating = false;
        }

        private void btnNewEmptyInstance_Click(object sender, EventArgs e) //nowa pusta instancja -> manual
        {
            using (var manualInputDialog = new ManualInstanceEntryForm())
            {
                if (manualInputDialog.ShowDialog() == DialogResult.OK)
                {
                    _currentInstance = manualInputDialog.CreatedInstance;
                    if (_currentInstance == null) 
                    {
                        _currentInstance = InstancePDP.CreateEmptyForUserFill();
                    }
                }
                else
                {
                    if (_currentInstance == null)
                        _currentInstance = InstancePDP.CreateEmptyForUserFill();
                }
            }
            DisplayInstanceData();
        }

        private void btnAddDValue_Click(object sender, EventArgs e)
        {
            if (_currentInstance == null) _currentInstance = InstancePDP.CreateEmptyForUserFill();

            _currentInstance.D.Add(1); 
            _currentInstance.InvalidateOriginalSolutionInfo();
            DisplayInstanceData();

            if (dgvInstanceD.Rows.Count > 0)
            {
                int newRowIdx = dgvInstanceD.Rows.Count - 1;
                dgvInstanceD.CurrentCell = dgvInstanceD.Rows[newRowIdx].Cells["ValueColumn"];
                dgvInstanceD.BeginEdit(true);
            }
        }

        private void btnRemoveDValue_Click(object sender, EventArgs e)
        {
            if (_currentInstance == null || !_currentInstance.D.Any()) { MessageBox.Show("Instancja D jest pusta.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            if (dgvInstanceD.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvInstanceD.SelectedRows.Cast<DataGridViewRow>().OrderByDescending(r => r.Index))
                {
                    if (row.Index >= 0 && row.Index < _currentInstance.D.Count) _currentInstance.D.RemoveAt(row.Index);
                }
            }
            else if (dgvInstanceD.CurrentRow != null)
            {
                int indexToRemove = dgvInstanceD.CurrentRow.Index;
                if (indexToRemove >= 0 && indexToRemove < _currentInstance.D.Count) _currentInstance.D.RemoveAt(indexToRemove);
            }
            else { MessageBox.Show("", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            _currentInstance.InvalidateOriginalSolutionInfo();
            DisplayInstanceData();
        }

        private void dgvInstanceD_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isDgvUpdating || e.RowIndex < 0 || e.ColumnIndex < 0) return;
        }

        private void dgvInstanceD_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            if (_isDgvUpdating || e.RowIndex < 0 || e.ColumnIndex < 0 || _currentInstance == null) return;

            if (e.RowIndex >= _currentInstance.D.Count)
            {
                DisplayInstanceData(); 
                return;
            }

            DataGridViewCell cell = dgvInstanceD.Rows[e.RowIndex].Cells[e.ColumnIndex]; 
            string newValueStr = cell.Value?.ToString();


            if (int.TryParse(newValueStr, out int newValueFromCell) && newValueFromCell > 0)
            {
                if (_currentInstance.D[e.RowIndex] != newValueFromCell)
                {
                    _currentInstance.D[e.RowIndex] = newValueFromCell;
                    _currentInstance.InvalidateOriginalSolutionInfo();
                }
            }
            else
            {
                MessageBox.Show("B³¹f. Musi byæ liczba ca³kowita.", "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

            DisplayInstanceData();
        }

        private void btnSaveInstance_Click(object sender, EventArgs e)
        {
            if (_currentInstance == null) { MessageBox.Show("Brak instancji.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (dgvInstanceD.IsCurrentCellInEditMode) dgvInstanceD.EndEdit();

            if (saveFileDialogInstance.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialogInstance.FileName))
                    {
                        writer.WriteLine("[D_WARTOSCI]");
                        if (_currentInstance.D != null && _currentInstance.D.Any()) { _currentInstance.SortD(); foreach (int d_val in _currentInstance.D) writer.WriteLine(d_val); }
                        writer.WriteLine("[P_OPT]");
                        if (_currentInstance.P_OptimalOrKnownSource != null && _currentInstance.P_OptimalOrKnownSource.Any()) { foreach (int p_val in _currentInstance.P_OptimalOrKnownSource.OrderBy(p => p)) writer.WriteLine(p_val); }
                        writer.WriteLine("[M_OPT_WIELKOSC]"); writer.WriteLine(_currentInstance.M_OptimalOrKnownSourceSize);
                        writer.WriteLine("[M_PO_BLEDACH]"); writer.WriteLine(_currentInstance.M_EstimatedOptimalAfterErrors);
                    }
                    MessageBox.Show("Zapisano.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show($"B³¹d zapisu: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void btnLoadInstance_Click(object sender, EventArgs e)
        {
            if (openFileDialogInstance.ShowDialog() == DialogResult.OK)
            {
                var loadedInstance = new InstancePDP(); 
                try
                {
                    var lines = File.ReadAllLines(openFileDialogInstance.FileName);
                    string currentSection = ""; List<int> tempD = new List<int>(); List<int> tempP = new List<int>();
                    int tempMOptSourceSize = 0; int tempMEstimated = -1;

                    foreach (var line in lines.Select(l => l.Trim()))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        if (line.StartsWith("[") && line.EndsWith("]")) { currentSection = line.ToUpper(); continue; }
                        switch (currentSection)
                        {
                            case "[D_WARTOSCI]": if (int.TryParse(line, out int d_val) && d_val > 0) tempD.Add(d_val); else throw new FormatException($"Z³a wartoœæ D: '{line}'."); break;
                            case "[P_OPT]": if (int.TryParse(line, out int p_val) && p_val >= 0) tempP.Add(p_val); else throw new FormatException($"Z³a wartoœæ P: '{line}'."); break;
                            case "[M_OPT_WIELKOSC]": if (!int.TryParse(line, out tempMOptSourceSize)) throw new FormatException($"Z³y M_OPT_S_SIZE: '{line}'."); break;
                            case "[M_PO_BLEDACH]": if (!int.TryParse(line, out tempMEstimated)) throw new FormatException($"Z³y M_ESTIM_A_ERR: '{line}'."); break;
                        }
                    }
                    loadedInstance.D = tempD;
                    if (tempP.Any() && tempMOptSourceSize == tempP.Count) loadedInstance.SetOriginalSolutionInfo(tempP.OrderBy(p => p).ToList(), tempMEstimated);
                    else if (!tempP.Any() && tempMOptSourceSize == 0) loadedInstance.SetOriginalSolutionInfo(new List<int>(), tempMEstimated); 
                    else if (tempP.Any() && tempMOptSourceSize != tempP.Count) { MessageBox.Show("B³¹d P_opt w pliku.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); loadedInstance.InvalidateOriginalSolutionInfo(); if (tempMEstimated != -1) loadedInstance.SetOriginalSolutionInfo(new List<int>(), tempMEstimated); }

                    _currentInstance = loadedInstance; DisplayInstanceData();
                    MessageBox.Show("Wczytano.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (FormatException formatEx) { MessageBox.Show($"B³¹d formatu: {formatEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); ClearDataDisplaysOnError("B³¹d formatu pliku"); }
                catch (Exception ex) { MessageBox.Show($"B³¹d wczytania: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); ClearDataDisplaysOnError("B³¹d wczytania pliku"); }
            }
        }

        private void btnConfirmAndClose_Click(object sender, EventArgs e)
        {
            if (dgvInstanceD.IsCurrentCellInEditMode) dgvInstanceD.EndEdit();
            if (_currentInstance == null || _currentInstance.D == null || !_currentInstance.D.Any())
            {
                if (MessageBox.Show("Instancja D jest pusta. Kontynuowaæ?", "Pytanie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
            }
            this.DialogResult = DialogResult.OK; this.Close();
        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e) { }
        private void dgvInstanceD_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}