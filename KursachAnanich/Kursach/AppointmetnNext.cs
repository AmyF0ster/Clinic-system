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
    public partial class AppointmetnNext : Form
    {
        public AppointmetnNext()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();

            a.AppointmentMake(textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, dateTimePicker1.Value, dateTimePicker2.Value, textBox7, a.Proc, label11, label12, label13);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Appointments app = new Appointments();
            app.Show();
            this.Close();
        }

        private void AppointmetnNext_Load(object sender, EventArgs e)
        {
           
        }
    }
}
