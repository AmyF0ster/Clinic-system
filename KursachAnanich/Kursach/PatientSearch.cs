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
    public partial class PatientSearch : Form
    {
        public PatientSearch()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {}

        private void PatientSearch_Load(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            Persons.DeSerListActivate();
            a.PatientTable(dataGridView1, Persons.people);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            Persons.DeSerListActivate();
            a.Search(textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, label9, label10, dataGridView1, Persons.people);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.Sort(radioButton1, radioButton2, radioButton3, radioButton4, radioButton5, radioButton6, dataGridView1);
        }
    }
}
