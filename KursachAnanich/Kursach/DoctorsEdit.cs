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
    public partial class DoctorsEdit : Form
    {
        public DoctorsEdit()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Persons a = new Persons();
            a.Select(dataGridView1, textBox1, textBox2, textBox3, dateTimePicker1, radioButton1, radioButton2, radioButton3, radioButton4);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Persons a = new Persons();
            a.Edit(dataGridView1, textBox1, textBox2, textBox3, dateTimePicker1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Persons a = new Persons();
            a.Delete(dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Persons a = new Persons();
            a.Add(dataGridView1, textBox1, textBox2, textBox3, dateTimePicker1, label6, label7, label8, radioButton1, radioButton2, radioButton3, radioButton4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Adminform a = new Adminform();
            a.Show();
            this.Close();
        }

        private void DoctorsEdit_Load(object sender, EventArgs e)
        {
            Persons a = new Persons();
            Persons.DeSerListActivate();
            a.DoctorTable(dataGridView1, Persons.people);
        }
    }
}
