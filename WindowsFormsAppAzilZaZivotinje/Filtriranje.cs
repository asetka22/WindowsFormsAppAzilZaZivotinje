using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppAzilZaZivotinje
{
    public partial class Filtriranje : Form
    {
        private ListBox listBoxRezultati;
        private ComboBox cmbVrsta;
        private ComboBox cmbStatus;

        public Filtriranje()
        {
            InitializeComponent();
            listBoxRezultati = Rezultati;
            cmbVrsta = this.Controls["VrstaComboBox"] as ComboBox; 
            cmbStatus = this.Controls["StatusComboBox"] as ComboBox; 
        }

        private void Filtriranje_Load(object sender, EventArgs e)
        {

        }
        private void btnFiltriraj_Click(object sender, EventArgs e)
        {
            var lista = Podaci.UcitajZivotinje();
            var rez = lista.Where(z => z.Vrsta == cmbVrsta.Text || z.Status == cmbStatus.Text).ToList();
            listBoxRezultati.DataSource = rez.Select(z => $"{z.Ime} - {z.Status}").ToList();
        }

        private void btnReset_Click(object sender, EventArgs e) => listBoxRezultati.DataSource = null;
    }
}
