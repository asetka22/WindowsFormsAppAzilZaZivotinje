using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsAppAzilZaZivotinje
{
    public partial class PregledZivotinja : Form
    {
        private List<Zivotinja> sveZivotinje;
        public PregledZivotinja()
        {
            InitializeComponent();
            this.Load += PregledZivotinja_Load;
            this.Zapisi.SelectedIndexChanged += Zapisi_SelectedIndexChanged;
        }

        private void PregledZivotinja_Load(object sender, EventArgs e)
        {
            sveZivotinje = Podaci.UcitajZivotinje();
            var prikaz = sveZivotinje.Select(z => $"{z.ID}|{z.Ime} ({z.Vrsta})").ToList();
            Zapisi.DataSource = prikaz;
            pictureBox1.Image = null;
        }

        private void Zapisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Zapisi.SelectedIndex < 0) return;
            try
            {
                var selected = Zapisi.SelectedItem as string;
                if (string.IsNullOrEmpty(selected)) return;
                var id = selected.Split('|')[0];
                var odabrana = sveZivotinje.FirstOrDefault(z => z.ID == id);
                if (odabrana == null) return;

                if (!string.IsNullOrWhiteSpace(odabrana.PutanjaSlike) && System.IO.File.Exists(odabrana.PutanjaSlike))
                    pictureBox1.ImageLocation = odabrana.PutanjaSlike;
                else
                    pictureBox1.Image = null;
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void PregledZivotinja_Load_1(object sender, EventArgs e)
        {

        }
    }

}
