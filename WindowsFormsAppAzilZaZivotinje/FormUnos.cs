using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace WindowsFormsAppAzilZaZivotinje
{
    public partial class FormUnos : Form
    {
        public FormUnos()
        {
            InitializeComponent();
        }

        private void FormUnos_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Zivotinja nova = new Zivotinja();
                nova.ID = Guid.NewGuid().ToString().Substring(0, 5);
                nova.Ime = textBox3.Text;
                nova.Vrsta = textBox2.Text;
                nova.Pasmina = textBox1.Text;
                nova.Spol = checkBox1.Checked ? "M" : "Ž";
                nova.Dob = (int)numericUpDown1.Value;

                nova.Status = "U azilu";
                nova.PutanjaSlike = "";
                nova.DatumDolaska = DateTime.Now;
                nova.DatumUdomljavanja = "";
                nova.Cijepljen = false;
                nova.Kastriran = false;
                nova.Napomena = "";
                nova.Udomitelj = "";
                nova.Kontakt = "";

                var lista = Podaci.UcitajZivotinje();
                lista.Add(nova);
                Podaci.SpremiZivotinje(lista);

                MessageBox.Show("Životinja je spremljena.", "Uspjeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.Load(openFileDialog1.FileName);

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

    }

}

