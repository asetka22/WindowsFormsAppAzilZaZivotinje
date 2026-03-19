using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsAppAzilZaZivotinje
{
    public partial class Filtriranje : Form
    {
        public Filtriranje()
        {
            InitializeComponent();

            this.Load += Filtriranje_Load;
            this.button1.Click += btnFiltriraj_Click;

            listBoxRezultati = Rezultati;
            cmbVrsta = comboBox1;
        }

        private ListBox listBoxRezultati;
        private ComboBox cmbVrsta;

        private void Filtriranje_Load(object sender, EventArgs e)
        {
            var lista = Podaci.UcitajZivotinje();
            var vrste = lista.Select(z => z.Vrsta).Distinct().OrderBy(x => x).ToList();
            var statusi = lista.Select(z => z.Status).Distinct().OrderBy(x => x).ToList();

            cmbVrsta.Items.Clear();
            cmbVrsta.Items.AddRange(vrste.Concat(statusi).ToArray());
        }

        private void btnFiltriraj_Click(object sender, EventArgs e)
        {
            var lista = Podaci.UcitajZivotinje();
            var kriterij = cmbVrsta.Text?.Trim();
            if (string.IsNullOrEmpty(kriterij))
            {
                listBoxRezultati.DataSource = null;
                return;
            }

            var rez = lista.Where(z => string.Equals(z.Vrsta, kriterij, StringComparison.OrdinalIgnoreCase)
                                     || string.Equals(z.Status, kriterij, StringComparison.OrdinalIgnoreCase))
                           .ToList();

            listBoxRezultati.DataSource = rez.Select(z => $"{z.ID}|{z.Ime} - {z.Status}").ToList();
        }

        private void btnReset_Click(object sender, EventArgs e) => listBoxRezultati.DataSource = null;
    }
}
