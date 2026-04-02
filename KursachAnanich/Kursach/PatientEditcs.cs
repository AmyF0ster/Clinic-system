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
    public partial class PatientEditcs : Form
    {
        public PatientEditcs()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.Delete(dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.AppointmentMake(textBox1, textBox2, textBox3, textBox4, textBox5, textBox7, dateTimePicker1.Value, dateTimePicker2.Value, textBox8, textBox6.Text, label12, label10, label11);
            dataGridView1.Rows.Clear();
            a.PatientTable(dataGridView1,Persons.people);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.Edit(dataGridView1, textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, dateTimePicker1, dateTimePicker2.Value);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.Select(dataGridView1, textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, dateTimePicker1, dateTimePicker2);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {}

        private void PatientEditcs_Load(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            Persons.DeSerListActivate();
            a.PatientTable(dataGridView1, Persons.people);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Adminform a = new Adminform();
            a.Show();
            this.Close();
        }
    }
}
