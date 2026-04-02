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
    public partial class UsersEdit : Form
    {
        public UsersEdit()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Adminform a = new Adminform();
            a.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Add(dataGridView1, textBox1, textBox2, textBox3, label4);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Edit(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Delete(dataGridView1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Users a = new Users();
            a.Select(dataGridView1, textBox1, textBox2, textBox3);
        }

        private void UsersEdit_Load(object sender, EventArgs e)
        {
            Users a = new Users();
            Users.DeSerListActivate();
            a.UsersTable(dataGridView1, Users.users);
        }
    }
}
