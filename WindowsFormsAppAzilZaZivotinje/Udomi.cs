using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsAppAzilZaZivotinje
{
    public partial class Udomi : Form
    {
        public Udomi()
        {
            InitializeComponent();
            this.Load += Udomi_Load;
            this.button1.Click += button1_Click;
        }

        private List<Zivotinja> svi;

        private void Udomi_Load(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            svi = Podaci.UcitajZivotinje();
            var dostupni = svi.Where(z => z.Status == "U azilu").ToList();
            Pregled.DataSource = dostupni.Select(z => $"{z.ID}|{z.Ime} ({z.Vrsta})").ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Pregled.SelectedItem == null) return;
            var selected = Pregled.SelectedItem as string;
            var id = selected.Split('|')[0];
            var lista = Podaci.UcitajZivotinje();
            var z = lista.FirstOrDefault(x => x.ID == id && x.Status == "U azilu");
            if (z != null)
            {
                z.Status = "Udomljen";
                z.Udomitelj = textBox1.Text;
                z.Kontakt = maskedTextBox1.Text;
                z.DatumUdomljavanja = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                Podaci.SpremiZivotinje(lista);
                MessageBox.Show("Uspješno udomljeno!");
                RefreshList();
            }
            else
            {
                MessageBox.Show("Odabrana životinja više nije dostupna.");
                RefreshList();
            }
        }
    }
}
