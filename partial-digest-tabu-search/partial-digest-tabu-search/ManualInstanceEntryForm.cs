using System;
using System.Collections.Generic;
using System.ComponentModel; 
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zaaw_Prog_w2 
{
    public partial class ManualInstanceEntryForm : Form
    {
        public InstancePDP CreatedInstance { get; private set; }

        public ManualInstanceEntryForm()
        {
            InitializeComponent(); 

            if (this.btnOk != null) 
                this.btnOk.DialogResult = DialogResult.OK;
            if (this.btnCancel != null)
                this.btnCancel.DialogResult = DialogResult.Cancel;
        }

        private List<int> ParseIntListFromString(string inputText, bool allowZeroAndNegative)
        {
            var list = new List<int>();
            if (string.IsNullOrWhiteSpace(inputText))
            {
                return list;
            }

            var parts = inputText.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                if (int.TryParse(part.Trim(), out int val))
                {
                    if (!allowZeroAndNegative && val <= 0)
                    {
                        throw new FormatException($"Wartość '{val}' w zbiorze D musi być dodatnia.");
                    }
                    if (allowZeroAndNegative && val < 0 && !inputText.Contains("-")) 
                    {
                    }

                    if (allowZeroAndNegative && val < 0)
                    {
                        throw new FormatException($"Wartość '{val}' w zbiorze P musi być dodatnia lub 0.");
                    }


                    list.Add(val);
                }
                else
                {
                    throw new FormatException($"Blad '{part.Trim()}'.");
                }
            }
            return list.Distinct().OrderBy(x => x).ToList(); 
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                //zbior D
                List<int> dValues = ParseIntListFromString(txtDValues.Text, allowZeroAndNegative: false);
                if (!dValues.Any()) 
                {
                    MessageBox.Show("Zbiór D nie może być pusty.", "Błąd danych", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None; 
                    return;
                }

                //zbior P
                List<int> pOptValues = ParseIntListFromString(txtPOptValues.Text, allowZeroAndNegative: true); // P_opt może zawierać 0

                //M
                int mOptKnown = 0; 
                if (!string.IsNullOrWhiteSpace(numMOptKnown.Text))
                {
                    if (int.TryParse(numMOptKnown.Text.Trim(), out int parsedM))
                    {
                        if (parsedM >= 0)
                        {
                            mOptKnown = parsedM;
                        }
                        else
                        {
                            MessageBox.Show("Rozmiar M_opt (dla P_opt) ma być nieujemny.", "Błąd ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            this.DialogResult = DialogResult.None;
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Rozmiar M_opt (dla P_opt) ma być całkowity.", "Błąd ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.None;
                        return;
                    }
                }

                //Spojnosc P i M
                if (pOptValues.Any()) 
                {
                    if (pOptValues.Count != mOptKnown)
                    {
                        MessageBox.Show($" P_opt ({pOptValues.Count}) nie zgadza się z  M_opt ({mOptKnown}).", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.None;
                        return;
                    }
                }
                else 
                {
                    if (mOptKnown > 0) 
                    {
                        MessageBox.Show("P_opt jest pusty", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.None;
                        return;
                    }
                }

                CreatedInstance = new InstancePDP(); //ok ->instancja
                CreatedInstance.D = dValues; 

                if (mOptKnown > 0 && pOptValues.Any() && pOptValues.Count == mOptKnown)
                {

                    CreatedInstance.SetOriginalSolutionInfo(pOptValues, mOptKnown);
                }
                else
                {
                    CreatedInstance.InvalidateOriginalSolutionInfo();
                }

            }
            catch (FormatException ex) 
            {
                MessageBox.Show($"Zły format: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None; 
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Błąd: {ex.Message}", "Błąd ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}