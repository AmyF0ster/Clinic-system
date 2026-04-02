using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursach
{
    public partial class DoctorSearch : Form
    {
        public DoctorSearch()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Persons a = new Persons();
            a.Sort(radioButton1, radioButton2, radioButton3, dataGridView1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Patientform pat = new Patientform();
            pat.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Persons a = new Persons();
            a.DoctorSearch(textBox1, textBox2, textBox3, label6, dataGridView1, Persons.people);
        }

        private void DoctorSearch_Load(object sender, EventArgs e)
        {

        }
    }
}
