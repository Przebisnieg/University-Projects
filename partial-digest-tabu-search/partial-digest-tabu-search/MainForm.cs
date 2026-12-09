using System;
using System.Linq; 
using System.Windows.Forms;

namespace Zaaw_Prog_w2 
{
    public partial class MainForm : Form
    {
        public InstancePDP CurrentInstance { get; private set; }

        public MainForm()
        {
            InitializeComponent(); 
            UpdateUIBasedOnInstance(); //st po
        }

        private void UpdateUIBasedOnInstance()
        {
            DisplayCurrentInstanceDInUI();
            DisplayCurrentOptimalInfoInUI();

            bool instanceIsReady = (CurrentInstance != null && CurrentInstance.D != null && CurrentInstance.D.Any()); //przynajmniej jeden el

            if (this.btnSetAlgorithmParameters != null)
            {
                this.btnSetAlgorithmParameters.Enabled = instanceIsReady;
            }

            if (this.lblStatusInfo != null)
            {
                this.lblStatusInfo.Text = instanceIsReady ? $"Załadowana instancja: {CurrentInstance.D.Count} elementów D." : "Brak załadowanej instancji.";
            }
        }

        private void DisplayCurrentInstanceDInUI()
        {
            if (this.dgvMainInstanceD == null) return;

            this.dgvMainInstanceD.Rows.Clear();

            if (CurrentInstance != null && CurrentInstance.D != null && CurrentInstance.D.Any())
            {
                this.dgvMainInstanceD.SuspendLayout();
                foreach (int val in CurrentInstance.D)
                {
                    this.dgvMainInstanceD.Rows.Add(new object[] { val });
                }
                this.dgvMainInstanceD.ResumeLayout();
            }
        }

        private void DisplayCurrentOptimalInfoInUI()
        {
            if (this.dgvMainOptimalInfo == null) return;

            this.dgvMainOptimalInfo.Rows.Clear();

            if (CurrentInstance != null)
            {
                this.dgvMainOptimalInfo.SuspendLayout();

                string mOptSourceSizeDisplay = CurrentInstance.M_OptimalOrKnownSourceSize > 0 ?
                                               CurrentInstance.M_OptimalOrKnownSourceSize.ToString() :
                                               "N/A"; 
                this.dgvMainOptimalInfo.Rows.Add("Rozmiar P_opt źródłowego (m)", mOptSourceSizeDisplay);

                if (CurrentInstance.P_OptimalOrKnownSource != null && CurrentInstance.P_OptimalOrKnownSource.Any())
                {
                    this.dgvMainOptimalInfo.Rows.Add("P_opt źródłowe (punkty):", $"(łącznie {CurrentInstance.P_OptimalOrKnownSource.Count})");

                    foreach (int p_val in CurrentInstance.P_OptimalOrKnownSource.OrderBy(p => p).Take(5)) 
                    {
                        this.dgvMainOptimalInfo.Rows.Add("  - Punkt P", p_val.ToString());
                    }
                    if (CurrentInstance.P_OptimalOrKnownSource.Count > 5)
                    {
                        this.dgvMainOptimalInfo.Rows.Add("  ...", "(więcej)");
                    }
                }
                else
                {
                    this.dgvMainOptimalInfo.Rows.Add("P_opt źródłowe (punkty)", "- brak -");
                }

                string mEstimatedDisplay = CurrentInstance.M_EstimatedOptimalAfterErrors != -1 ?
                                           CurrentInstance.M_EstimatedOptimalAfterErrors.ToString() :
                                           "N/A";
                if (CurrentInstance.M_OptimalOrKnownSourceSize == 0 && CurrentInstance.M_EstimatedOptimalAfterErrors == -1)
                {
                    mEstimatedDisplay = "- nieoszacowane -";
                }
                this.dgvMainOptimalInfo.Rows.Add("Oszac. m dla D (po błędach)", mEstimatedDisplay);

                this.dgvMainOptimalInfo.ResumeLayout();
            }
            else
            {
                this.dgvMainOptimalInfo.Rows.Add("Informacje o P_opt", "Brak danych");
            }
        }

        private void btnManageInstance_Click(object sender, EventArgs e)
        {
            using (InstanceEditorForm instanceForm = new InstanceEditorForm(this.CurrentInstance))
            {
                DialogResult result = instanceForm.ShowDialog(this); 
                if (result == DialogResult.OK)
                {
                    this.CurrentInstance = instanceForm.GetInstance(); //nowa instancja
                    UpdateUIBasedOnInstance(); 
                }
            }
        }

        private void btnSetAlgorithmParameters_Click(object sender, EventArgs e)
        {
            if (this.CurrentInstance == null || this.CurrentInstance.D == null || !this.CurrentInstance.D.Any())
            {
                MessageBox.Show("Brak instancji", "Brak instancji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (AlgorithmParametersForm paramsForm = new AlgorithmParametersForm(this.CurrentInstance))
            {

                paramsForm.ShowDialog(this);
            }
        }
    }
}