using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Zaaw_Prog_w2
{
    public partial class ResultsForm : Form
    {
        private string _resultsContent;

        public ResultsForm(string results)
        {
            InitializeComponent();

            _resultsContent = results; 

            if (this.txtResultsDisplay != null) 
            {
                this.txtResultsDisplay.Text = _resultsContent;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK; 
            this.Close();
        }

        private void btnSaveResults_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_resultsContent)) 
            {
                MessageBox.Show("Brak wyników do zapisania.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
                sfd.DefaultExt = "txt";
                sfd.Title = "Zapisz wyniki algorytmu";
                sfd.FileName = $"PDP_Results_{DateTime.Now:yyyyMMdd_HHmmss}.txt"; 

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, _resultsContent); 
                        MessageBox.Show("Zapisano", "Zapisano", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Blad zapisu: {ex.Message}", "Błąd zapisu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
