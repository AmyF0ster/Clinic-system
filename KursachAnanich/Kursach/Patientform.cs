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
    public partial class Patientform : Form
    {
        public Patientform()
        {
            InitializeComponent();
        }

        private void Patientform_Load(object sender, EventArgs e)
        {
            Persons a = new Persons();
            Persons.DeSerListActivate();
            a.DoctorTable(tabldoctors, Persons.people);

        }


        private void tabldoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SearchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorSearch search = new DoctorSearch();
            search.Show();
            this.Close();
        }

        private void CloseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Appointments app = new Appointments();
            app.Show();
            this.Close();
        }
    }
}
