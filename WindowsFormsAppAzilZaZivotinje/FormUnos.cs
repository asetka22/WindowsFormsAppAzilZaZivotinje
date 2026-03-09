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
                if (checkBox1.Checked == true)
                {
                    nova.Spol = "M";
                }
                else
                {
                    nova.Spol = "Ž";
                }
                nova.Dob = (int)numericUpDown1.Value;
                nova.Status = ""; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

