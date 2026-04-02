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
    public partial class Doctorform : Form
    {
        public Doctorform()
        {
            InitializeComponent();
        }

        private void Doctorform_Load(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
           Persons.DeSerListActivate();
            a.PatientTable(Schedule,Persons.people);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.Schedule(dateTimePicker1.Value.ToShortDateString(), Schedule);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            Persons.DeSerListActivate();
            a.PatientTable(Schedule, Persons.people);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PatientSearch pat = new PatientSearch();
            pat.Show();
            this.Close();
        }
    }
}
