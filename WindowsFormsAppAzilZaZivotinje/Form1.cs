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
    public partial class FrmPocetna : Form
    {
        public FrmPocetna()
        {
            InitializeComponent();
        }

        private void FrmPocetna_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormUnos f = new FormUnos();
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PregledZivotinja f = new PregledZivotinja();
            f.ShowDialog();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Filtriranje f = new Filtriranje();
            f.ShowDialog();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Udomi f = new Udomi();
            f.ShowDialog();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Statistika f = new Statistika();
            f.ShowDialog();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
