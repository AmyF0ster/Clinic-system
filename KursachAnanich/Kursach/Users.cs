using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Kursach
{
    [Serializable]
    internal class Users
    {
        public static List<Autorization> users = new List<Autorization>();
        public static void SerListActivate()
        {
            FileStream fss = new FileStream("Users.xml", FileMode.Create, FileAccess.Write);
            XmlSerializer sers = new XmlSerializer(typeof(List<Autorization>), new Type[] { typeof(Autorization) });
            sers.Serialize(fss, users);
            fss.Close();
        }
        public static void DeSerListActivate()
        { 
            FileStream fsd = new FileStream("Users.xml", FileMode.Open, FileAccess.Read);
            XmlSerializer serd = new XmlSerializer(typeof(List<Autorization>), new Type[] { typeof(Autorization) });
            users = (List<Autorization>)serd.Deserialize(fsd);
            fsd.Close();
        }
        public static void Activate(string log, string pass)
        {
            DeSerListActivate();
            int wrong = 0;
            foreach (Autorization user in users)
            {
                if (user.Login == log && user.Password == pass)
                {
                    if (user.Role == "admin")
                    {
                        Adminform admin = new Adminform();
                        admin.Show();
                        
                    }
                    else
                    {
                        if (user.Role == "doctor")
                        {
                            Doctorform doc = new Doctorform();
                            doc.Show();
                           
                        }
                        else
                        {
                            if (user.Role == "user")
                            {
                                Patientform pat = new Patientform();
                                pat.Show();
                               
                            }
                           
                        }
                    }
                }
                else { wrong++; }
            }
            if (wrong ==users.Count)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void UsersTable(DataGridView table, List<Autorization> a)
        {
            DeSerListActivate();
            foreach (Autorization user in users)
            { table.Rows.Add(user.Login, user.Password, user.Role); }
        }

        public void Add(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3,  Label label13)
        {
            DeSerListActivate();
            label13.Text = "";
            int k1 = 0, k2 = 0;
            if (string.IsNullOrEmpty(tb1.Text)|| string.IsNullOrEmpty(tb2.Text)|| string.IsNullOrEmpty(tb3.Text))
            { label13.Text = "Поля не могут быть пустым"; return; }
            else
            {
                for (int i = 0; i < users.Count; i++)
                {
                   if (users[i].Equals(new Autorization(tb1.Text, tb2.Text, tb3.Text)))
                   {
                       k2++;
                   }
                    else { k1++; }
                }     
            }
            if (k2 > 0)
            {
                label13.Text = "Такая запись уже существует";
            }
            else
            {
                if (k1 == users.Count)
                {
                    users.Add(new Autorization(tb1.Text, tb2.Text, tb3.Text));
                    MessageBox.Show("Вы успешно создали запись, молодец", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            SerListActivate();
            table.Rows.Clear();
            UsersTable(table, users);
        }
        public void Delete(DataGridView tabl1)
        {
            int count = 0;
            for (int i =0; i<users.Count; i++)
            {
            if (users[i].Role=="admin")
                {
                    count++;
                }
            }
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int k = tabl1.CurrentRow.Index;
                if (count == 1 && users[k].Role == "admin")
                {
                    MessageBox.Show("Должен быть хотя бы 1 админ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else { 
                if (k >= 0 && k < tabl1.RowCount)
                {
                    DeSerListActivate();
                    users.RemoveAt(k);
                    tabl1.Rows.RemoveAt(k);
                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                }
                SerListActivate();
                tabl1.Rows.Clear();
                UsersTable(tabl1, users);
            }
        }
        public void Edit(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3)
        {
            DeSerListActivate();
            int k = table.CurrentRow.Index;
            users[k].Login = tb1.Text;
            users[k].Password= tb2.Text;
            users[k].Role = tb3.Text;
            SerListActivate();
            table.Rows.Clear();
            UsersTable(table, users);
        }
        public void Select(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3)
        {
            int k = table.CurrentRow.Index;
            if (k>=0)
            {
                tb1.Text = table.Rows[k].Cells[0].Value.ToString();
                tb2.Text = table.Rows[k].Cells[1].Value.ToString();
                tb3.Text = table.Rows[k].Cells[2].Value.ToString();
            }
        } 
    }
}
