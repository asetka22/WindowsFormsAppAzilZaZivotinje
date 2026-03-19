using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsAppAzilZaZivotinje
{
    public partial class Statistika : Form
    {
        public Statistika()
        {
            InitializeComponent();
            this.Load += Statistika_Load;
        }

        private void Statistika_Load(object sender, EventArgs e)
        {
            var lista = Podaci.UcitajZivotinje();
            listBox1.Items.Clear();
            listBox1.Items.Add($"Ukupno životinja: {lista.Count}");
            var trenutno = lista.Count(z => z.Status != "Udomljen");
            listBox1.Items.Add($"Trenutno u azilu: {trenutno}");
            var udomljeni = lista.Count(z => z.Status == "Udomljen");
            listBox1.Items.Add($"Udomljeni: {udomljeni}");
            if (lista.Any())
                listBox1.Items.Add($"Prosječna dob: {lista.Average(z => z.Dob):F1}");
            else
                listBox1.Items.Add("Prosječna dob: N/A");

            listBox1.Items.Add("Broj po vrstama:");
            foreach (var g in lista.GroupBy(z => z.Vrsta).OrderBy(g => g.Key))
            {
                listBox1.Items.Add($"  {g.Key}: {g.Count()}");
            }
        }
    }
}
