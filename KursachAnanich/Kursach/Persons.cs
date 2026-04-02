using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Kursach
{
    [Serializable]
    internal class Persons
    {
        public static List<Person> people = new List<Person>();
        public static void SerListActivate()
        {

            FileStream fss = new FileStream("People.xml", FileMode.Create, FileAccess.Write);
            XmlSerializer sers = new XmlSerializer(typeof(List<Person>), new Type[] { typeof(Doctor), typeof(Appointment) });
            sers.Serialize(fss, people);
            fss.Close();
        }
        public static void DeSerListActivate()
        { 
            FileStream fsd = new FileStream("People.xml", FileMode.Open, FileAccess.Read);
            XmlSerializer serd = new XmlSerializer(typeof(List<Person>), new Type[] { typeof(Doctor), typeof(Appointment) });
            people = (List<Person>)serd.Deserialize(fsd);
            fsd.Close();
        }
        public static void AddInList()
        {
           
            people.Add(new Doctor("Андрей", "Коржиков", "Витальевич",new DateTime(1990,8,3), "Хирург"));
            people.Add(new Doctor("Яна", "Печковская", "Сергеевна", new DateTime(2004, 11, 2), "Стоматолог"));
            people.Add(new Doctor("Владимир", "Остапов", "Юрьевич", new DateTime(1999, 2, 7), "Оториноларинголог"));
            people.Add(new Doctor("Петр", "Лыжин", "Елисеевич", new DateTime(1987, 3, 14), "Травматолог"));
            people.Add(new Appointment("Ахсан", "Эшовский", "", new DateTime(2000, 12, 11), "Гангрена", "Лактоза", new DateTime(2024, 12, 29, 12, 30,0), "Проведение операции"));
            people.Add(new Appointment("Сэмми", "Исса", "", new DateTime(2004, 1, 4), "Гангрена", "---", new DateTime(2025, 1, 12, 15, 30, 0), "Проведение операции"));
            people.Add(new Appointment("Кассиопея", "Звездная", "Эльдаровна", new DateTime(2003, 9, 18), "---", "---", new DateTime(2025, 1, 5, 18, 30, 0), "Осмотр"));
            people.Add(new Appointment("Радомир", "Лунный", "Тихомирович", new DateTime(2006, 6, 10), "---", "---", new DateTime(2025, 1, 13, 14, 30, 0), "Осмотр"));
            SerListActivate();
        }
        public void DoctorTable(DataGridView tabldoctors, List<Person> a)
        {
            DeSerListActivate();
            tabldoctors.Rows.Clear();
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] is Doctor)
                {

                    tabldoctors.Rows.Add(a[i].LastName + " " + a[i].Name + " " + a[i].Pathronymic, a[i].BirthDate.ToShortDateString(), a[i].ToString());
                }
            }
        }
        public void SpecialitySort (List<Person> a, DataGridView tabldoctors)
        {
           
            a.Sort(Person.SortBySpeciality);
            DoctorTable(tabldoctors, a);
        }
        public void DoctorLastNameSort(List<Person> a, DataGridView tabldoctors)
        {
           
            a.Sort(Person.SortByName);
            DoctorTable(tabldoctors, a);
        }
        public void DoctorBirtDateSort(List<Person> a, DataGridView tabldoctors)
        {
           
            a.Sort(Person.SortByBirthDate);
            DoctorTable(tabldoctors, a);

        }
        public void Sort(RadioButton a, RadioButton b, RadioButton c, DataGridView doctable)
        {
            DeSerListActivate();
        if (a.Checked)
            {
                DoctorBirtDateSort(people, doctable);
            }
        if (b.Checked)
            {
                DoctorLastNameSort(people, doctable);
            }
        if  (c.Checked)
            {
                SpecialitySort(people, doctable);
            }
        }
        public List<Person> DoctorsNameSearch (TextBox text, List<Person> a)
        {
            List<Person> c = new List<Person>();
            for (int i =0; i<a.Count; i++)
            {
                if (a[i] is Doctor)
                {
                    if (a[i].Name == text.Text)
                    {
                        c.Add(a[i]);
                    }
                    else
                    {
                        if (a[i].LastName ==text.Text)
                        {
                            c.Add(a[i]);
                        }
                        else
                        {
                            if (a[i].Pathronymic==text.Text)
                            {
                                c.Add(a[i]);
                            }
                        }
                    }
                }
            }
            return c;
        }
        public List<Person> DoctorsSpecialitySearch(TextBox text, List<Person> a)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] is Doctor)
                {
                    if (a[i].ToString()==text.Text)
                    {
                        c.Add(a[i]);
                    }
                }
            }
            return c;
        }
        public List<Person> DoctorsBirtDateSearch(TextBox text, Label label6, List<Person> a)
        {
            label6.Text = "";
            List<Person> c = new List<Person>();
            if (DateTime.TryParse(text.Text, out DateTime birthdate))
            {
                for (int i = 0; i < a.Count; i++)
                {
                    if (a[i] is Doctor)
                    {
                        if (a[i].BirthDate == birthdate)
                        {
                            c.Add(a[i]);
                        }
                    }
                }
            }
            else { label6.Text = "Неправильный ввод данных"; }
            return c;
        }

        public void DoctorSearch(TextBox textBox1, TextBox textBox2, TextBox textBox3, Label label6, DataGridView table, List<Person> a)
        {
            DeSerListActivate();
            if(string.IsNullOrEmpty(textBox1.Text))
            { }
            else 
            {  DoctorTable(table, DoctorsNameSearch(textBox1, a));}
            if (string.IsNullOrEmpty(textBox2.Text))
            { }
            else
            { DoctorTable(table, DoctorsBirtDateSearch(textBox2, label6, a)); }
            if (string.IsNullOrEmpty(textBox3.Text))
            { }
            else
            { DoctorTable(table, DoctorsSpecialitySearch(textBox3, a)); }

        }
        public void Select(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3,  DateTimePicker dtp1, RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            {
                string FIO = table.Rows[k].Cells[0].Value.ToString();
                string[] fio = FIO.Split(' ');
                tb1.Text = fio[1];
                tb2.Text = fio[0];
                if (fio.Length == 3)
                {
                    tb3.Text = fio[2];
                }
                dtp1.Value = Convert.ToDateTime(table.Rows[k].Cells[1].Value);
                if (table.Rows[k].Cells[2].Value.ToString()== "Травматолог")
                {
                    rb1.Checked=true;
                }  
                else 
                {
                    if (table.Rows[k].Cells[2].Value.ToString() == "Стоматолог")
                    {
                        rb2.Checked = true;
                    }
                    else {
                        if (table.Rows[k].Cells[2].Value.ToString() == "Хирург")
                        {
                            rb3.Checked = true;
                        }
                        else {
                            if (table.Rows[k].Cells[2].Value.ToString() == "Оториноларинголог")
                            {
                                rb4.Checked = true;
                            }
                        }
                    }
                }
            }
        }
        public void Edit(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3,  DateTimePicker dtp1)
        {
            DeSerListActivate();
            int k = table.CurrentRow.Index;
            Doctor doc = people.OfType<Doctor>().ToList()[k];
            doc.Name = tb1.Text;
            doc.LastName = tb2.Text;
            doc.Pathronymic = tb3.Text;
            doc.BirthDate = dtp1.Value;
            SerListActivate();
            table.Rows.Clear();
            DoctorTable(table, people);
        }

        public void Delete(DataGridView tabl1)
        {
            DeSerListActivate();
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int k = tabl1.CurrentRow.Index;
                
                if (k >= 0 && k < tabl1.RowCount)
                {
                    Doctor doc = Persons.people.OfType<Doctor>().ToList()[k];
                    people.Remove(doc);
                    tabl1.Rows.RemoveAt(k);
                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                SerListActivate();
                tabl1.Rows.Clear();
                DoctorTable(tabl1, people);
            }
  
        }
        public void Add (DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3,  DateTimePicker dtp1, Label label11, Label label12, Label label13, RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4 )
        {
            DeSerListActivate();
            label12.Text = "";
            label11.Text = "";
            label13.Text = "";
            int k1 = 0,  k2 = 0, k3=0;
            string speciality="";
            if (rb1.Checked)
            { speciality = "Травматолог"; }
            if (rb2.Checked)
            { speciality = "Стоматолог"; }
            if (rb3.Checked)
            { speciality = "Хирург"; }
            if (rb4.Checked)
            { speciality = "Оториноларинголог"; }
            if (string.IsNullOrEmpty(tb1.Text))
            { label11.Text = "Поле *Имя* не может быть пустым"; return; }
            else
            {
                if (string.IsNullOrEmpty(tb2.Text))
                { label12.Text = "Поле *Фамилия* не может быть пустым"; return; }
                else
                {
                    if (rb1.Checked == false && rb2.Checked == false && rb3.Checked == false && rb4.Checked == false)
                    {
                        label13.Text = "Нужно выбрать специальность"; return;
                    }
                    else {
                        for (int i = 0; i < people.Count; i++)
                        {
                            if (people[i].Equals( new Doctor(tb1.Text, tb2.Text, tb3.Text, dtp1.Value, speciality)))
                            {
                                k2++;
                            }

                            else { k1++; }
                        }
                    }
                }
            }
            if (k2 > 0)
            {
                label13.Text = "Такая запись уже существует";
            }
            else
            {
               if (k1 == people.Count)
               {
                    people.Add(new Doctor(tb1.Text, tb2.Text, tb3.Text, dtp1.Value, speciality));
                    MessageBox.Show("Вы успешно создали запись, молодец", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
               }
            }
            SerListActivate();
            DoctorTable(table, people);
        }
    }
    }
    
