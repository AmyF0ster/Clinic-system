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
    public partial class Adminform : Form
    {
        public Adminform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DoctorSearch doc = new DoctorSearch();
            doc.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PatientSearch pat = new PatientSearch();
            pat.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PatientEditcs pat = new PatientEditcs();
            pat.Show();
            this.Close();
        }

        private void Adminform_Load(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {
            DoctorsEdit a = new DoctorsEdit();
            a.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UsersEdit a = new UsersEdit();
            a.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Secret a = new Secret();
            a.Show(); this.Close(); 
        }
    }
}
