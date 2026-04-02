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
    public partial class Appointments : Form
    {
        public Appointments()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Appointments_Load(object sender, EventArgs e)
        {

        }

        private void radioButton13_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentList a = new AppointmentList();
            a.PocedureCheck(radioButton1, radioButton2, radioButton3, radioButton4, radioButton5, radioButton6, radioButton7, radioButton8, radioButton9, radioButton10, radioButton11, radioButton12, radioButton13, radioButton14, radioButton15, radioButton16, radioButton17, radioButton18, radioButton19, radioButton20);
            if (a.Count == 4)
            { label8.Text = "Чтобы продолжить вы должны выбрать хотя бы одну процедуру"; }
            else
            {
                AppointmetnNext next = new AppointmetnNext();
                next.Show();
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Patientform pat = new Patientform();
            pat.Show();
            this.Close();
        }
    }
}
