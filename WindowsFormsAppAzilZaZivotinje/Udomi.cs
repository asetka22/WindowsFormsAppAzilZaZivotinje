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
    public partial class Udomi : Form
    {
        public Udomi()
        {
            InitializeComponent();
        }

        private void Udomi_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var lista = Podaci.UcitajZivotinje();
            var z = lista.FirstOrDefault(x => x.Ime == Pregled.Text && x.Status == "U azilu");
            if (z != null)
            {
                z.Status = "Udomljen";
                z.Udomitelj = textBox1.Text;
                z.Kontakt = maskedTextBox1.Text;
                
                z.DatumUdomljavanja = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                Podaci.SpremiZivotinje(lista);
                MessageBox.Show("Uspješno udomljeno!");
            }
        }
    }
}
