namespace Kursach
{
    [Serializable]
    internal class AppointmentList
    {
        Procedure dentist = new Procedure("Стоматолог");
        Procedure surgeon = new Procedure("Хирург");
        Procedure lor = new Procedure("Оториноларинголог");
        Procedure traumatologist = new Procedure("Травматолог");
        string proc;
        public string Proc
        {
            get { return proc; }
        }

        public void PatientTable(DataGridView tabldoctors, List<Person> a)
        {
            Persons.DeSerListActivate();
            tabldoctors.Rows.Clear();
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] is Appointment p)
                {
                    tabldoctors.Rows.Add(p.LastName + " " + p.Name + " " + a[i].Pathronymic, p.BirthDate.ToShortDateString(), p.Disease, p.Allergy, p.AppointmentDate, p.Procedure);
                }
            }
        }

        int count = 0;
        public int Count
        {
            get { return count; }
        }
        public void ProcedureChoiceSurgeon(RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4, RadioButton rb5)
        {
            if (rb1.Checked)
            {
                proc = surgeon[0];
            }
            else
            {
                if (rb2.Checked)
                { proc = surgeon[1]; }
                else
                {
                    if (rb3.Checked)
                    { proc = surgeon[2]; }
                    else
                    {
                        if (rb4.Checked)
                        { proc = surgeon[3]; }
                        else
                        {
                            if (rb5.Checked)
                            { proc = surgeon[4]; }
                            else { count++; }
                        }
                    }
                }
            }
        }
        public void ProcedureChoiceDentis(RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4, RadioButton rb5)
        {
            if (rb1.Checked)
            {
                proc = dentist[0];
            }
            else
            {
                if (rb2.Checked)
                { proc = dentist[1]; }
                else
                {
                    if (rb3.Checked)
                    { proc = dentist[2]; }
                    else
                    {
                        if (rb4.Checked)
                        { proc = dentist[3]; }
                        else
                        {
                            if (rb5.Checked)
                            { proc = dentist[4]; }
                            else { count++; }
                        }
                    }
                }
            }
        }

        public void ProcedureChoiceLor(RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4, RadioButton rb5)
        {
            if (rb1.Checked)
            {
                proc = lor[0];
            }
            else
            {
                if (rb2.Checked)
                { proc = lor[1]; }
                else
                {
                    if (rb3.Checked)
                    { proc = lor[2]; }
                    else
                    {
                        if (rb4.Checked)
                        { proc = lor[3]; }
                        else
                        {
                            if (rb5.Checked)
                            { proc = lor[4]; }
                            else { count++; }
                        }
                    }
                }
            }
        }

        public void ProcedureChoiceTraumatologist(RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4, RadioButton rb5)
        {
            if (rb1.Checked)
            {
                proc = traumatologist[0];
            }
            else
            {
                if (rb2.Checked)
                { proc = traumatologist[1]; }
                else
                {
                    if (rb3.Checked)
                    { proc = traumatologist[2]; }
                    else
                    {
                        if (rb4.Checked)
                        { proc = traumatologist[3]; }
                        else
                        {
                            if (rb5.Checked)
                            { proc = traumatologist[4]; }
                            else { count++; }
                        }
                    }
                }
            }
        }
        public void PocedureCheck(RadioButton rb1, RadioButton rb2, RadioButton rb3, RadioButton rb4, RadioButton rb5, RadioButton rb6, RadioButton rb7, RadioButton rb8, RadioButton rb9, RadioButton rb10, RadioButton rb11, RadioButton rb12, RadioButton rb13, RadioButton rb14, RadioButton rb15, RadioButton rb16, RadioButton rb17, RadioButton rb18, RadioButton rb19, RadioButton rb20)
        {
            ProcedureChoiceSurgeon(rb1, rb2, rb3, rb4, rb5);
            ProcedureChoiceTraumatologist(rb6, rb7, rb8, rb9, rb10);
            ProcedureChoiceDentis(rb11, rb13, rb12, rb15, rb14);
            ProcedureChoiceLor(rb16, rb17, rb18, rb19, rb20);
        }
        public void AppointmentMake(TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6, DateTime bd, DateTime ad, TextBox tb7, string proc, Label label11, Label label12, Label label13)
        {
            Persons.DeSerListActivate();
            label12.Text = "";
            label13.Text = "";
            label11.Text = "";
            int k1 = 0, k2 = 0, k3 = 0, k5 = 0;
            int hours = int.Parse(tb6.Text);
            int minutes = int.Parse(tb7.Text);
            if (string.IsNullOrEmpty(tb1.Text))
            {
                label12.Text = "Поле *Имя* не может быть пустым";
                return;
            }
            else
            {
                if (string.IsNullOrEmpty(tb2.Text))
                { label13.Text = "Поле *Фамилия* не может быть пустым"; return; }
                else
                {
                    if (hours <= 6 || hours >= 21)
                    {
                        label11.Text = "В это время поликлиника закрыта"; return;
                    }
                    else
                    {
                        for (int i = 0; i < Persons.people.Count; i++)
                        {
                            if (Persons.people[i] is Appointment p)
                            {
                                if (p.AppointmentDate == new DateTime(ad.Year, ad.Month, ad.Day, hours, minutes, 0))
                                {
                                    k1++;
                                }
                                else
                                {
                                    if (p.Equals(new Appointment(tb1.Text, tb2.Text, tb3.Text, bd, tb4.Text, tb5.Text, new DateTime(ad.Year, ad.Month, ad.Day, hours, minutes, 0), proc)))
                                    {
                                        k2++;
                                    }
                                    else
                                    {
                                        if (p.AppointmentDate.Date == ad.Date && Math.Abs((p.AppointmentDate - new DateTime(ad.Year, ad.Month, ad.Day, hours, minutes, 0)).TotalMinutes) <= 15)
                                        {
                                            k3++;
                                        }
                                        else
                                        { k5++; }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (k1 > 0)
            { label11.Text = "Эта дата уже занята"; }
            if (k2 > 0)
            {
                label11.Text = "Такая запись уже существует";
            }
            if (k3 > 0)
            {
                label11.Text = "Не меньше 15 минут между записями";
            }
            if (k5 == Persons.people.OfType<Appointment>().ToList().Count)
            {
                Persons.people.Add(new Appointment(tb1.Text, tb2.Text, tb3.Text, bd, tb4.Text, tb5.Text, new DateTime(ad.Year, ad.Month, ad.Day, hours, minutes, 0), proc));
                MessageBox.Show("Вы успешно записались на прием", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            Persons.SerListActivate();
        }
        public void Schedule(string date, DataGridView table)
        {
            Persons.DeSerListActivate();
            List<Person> list = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                {
                    if (p.AppointmentDate.ToShortDateString() == date)
                    {
                        list.Add(p);
                    }
                }
            }
            PatientTable(table, list);
        }
        public List<Person> NameSearch(TextBox text)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                {
                    if (p.Name == text.Text)
                    {
                        c.Add(p);
                    }
                    else
                    {
                        if (p.LastName == text.Text)
                        {
                            c.Add(p);
                        }
                        else
                        {
                            if (p.Pathronymic == text.Text)
                            {
                                c.Add(p);
                            }
                        }
                    }
                }

            }
            return c;
        }

        public List<Person> DiseaseSearch(TextBox text)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                {
                    if (p.Disease == text.Text)
                    {
                        c.Add(p);
                    }
                }
            }
            return c;
        }

        public List<Person> AllergySearch(TextBox text)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                {
                    if (p.Allergy == text.Text)
                    {
                        c.Add(p);
                    }
                }
            }
            return c;
        }

        public List<Person> ProcedureSearch(TextBox text)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                {
                    if (p.Procedure == text.Text)
                    {
                        c.Add(p);
                    }
                }
            }
            return c;
        }
        public List<Person> BirtDateSearch(TextBox text, Label label6)
        {
            label6.Text = "";
            List<Person> c = new List<Person>();
            if (DateTime.TryParse(text.Text, out DateTime birthdate))
            {
                for (int i = 0; i < Persons.people.Count; i++)
                {
                    if (Persons.people[i] is Appointment p)
                    {
                        if (p.BirthDate == birthdate)
                        {
                            c.Add(p);
                        }
                    }
                }
            }
            else { label6.Text = "Неправильный ввод данных"; }
            return c;
        }
        public List<Person> AppointmentDateSearch(TextBox text, Label label6)
        {
            label6.Text = "";
            List<Person> c = new List<Person>();
            if (DateTime.TryParse(text.Text, out DateTime appointdate))
            {
                for (int i = 0; i < Persons.people.Count; i++)
                {
                    if (Persons.people[i] is Appointment p)
                    {
                        if (p.AppointmentDate == appointdate)
                        {
                            c.Add(p);
                        }
                    }
                }
            }
            else { label6.Text = "Неправильный ввод данных"; }
            return c;
        }
        public void Search(TextBox textBox1, TextBox textBox2, TextBox textBox3, TextBox textBox4, TextBox textBox5, TextBox textBox6, Label label6, Label label7, DataGridView table, List<Person> a)
        {
            Persons.DeSerListActivate();
            if (string.IsNullOrEmpty(textBox1.Text))
            { }
            else
            { PatientTable(table, NameSearch(textBox1)); }
            if (string.IsNullOrEmpty(textBox2.Text))
            { }
            else
            { PatientTable(table, BirtDateSearch(textBox2, label6)); }
            if (string.IsNullOrEmpty(textBox3.Text))
            { }
            else
            { PatientTable(table, DiseaseSearch(textBox3)); }
            if (string.IsNullOrEmpty(textBox4.Text))
            { }
            else
            { PatientTable(table, AllergySearch(textBox4)); }
            if (string.IsNullOrEmpty(textBox5.Text))
            { }
            else
            { PatientTable(table, AppointmentDateSearch(textBox5, label7)); }
            if (string.IsNullOrEmpty(textBox6.Text))
            { }
            else
            { PatientTable(table, ProcedureSearch(textBox6)); }

        }
        public void LastNameSort(DataGridView table)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                { c.Add(p); }
            }
            c.Sort(Person.SortByName);
            PatientTable(table, c);
        }
        public void BirthDateSort(DataGridView table)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                { c.Add(p); }
            }
            c.Sort(Person.SortByBirthDate);
            PatientTable(table, c);
        }
        public void DiseaseSort(DataGridView table)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                { c.Add(p); }
            }
            c.Sort(Person.SortByDisease);
            PatientTable(table, c);
        }
        public void AllergySort(DataGridView table)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                { c.Add(p); }
            }
            c.Sort(Person.SortByAllergy);
            PatientTable(table, c);
        }
        public void AppointmentDateSort(DataGridView table)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                { c.Add(p); }
            }
            c.Sort(Person.SortByAppointmentDay);
            PatientTable(table, c);
        }
        public void ProcedureSort(DataGridView table)
        {
            List<Person> c = new List<Person>();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i] is Appointment p)
                { c.Add(p); }
            }
            c.Sort(Person.SortByProcedure);
            PatientTable(table, c);
        }

        public void Sort(RadioButton a, RadioButton b, RadioButton c, RadioButton d, RadioButton e, RadioButton f, DataGridView table)
        {
            Persons.DeSerListActivate();
            if (a.Checked)
            {
                BirthDateSort(table);
            }
            if (b.Checked)
            {
                DiseaseSort(table);
            }
            if (c.Checked)
            {
                AllergySort(table);
            }
            if (d.Checked)
            {
                AppointmentDateSort(table);
            }
            if (e.Checked)
            {
                ProcedureSort(table);
            }
            if (f.Checked)
            {
                LastNameSort(table);
            }
        }
        public void Delete(DataGridView tabl1)
        {
            Persons.DeSerListActivate();
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int k = tabl1.CurrentRow.Index;
                if (k >= 0 && k < tabl1.RowCount)
                {
                    Appointment patient = Persons.people.OfType<Appointment>().ToList()[k];
                    Persons.people.Remove(patient);
                    tabl1.Rows.RemoveAt(k);
                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Persons.SerListActivate();
                tabl1.Rows.Clear();
                PatientTable(tabl1, Persons.people);
            }
        }
        public void Select(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6, TextBox tb7, TextBox tb8, DateTimePicker dtp1, DateTimePicker dtp2)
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
                tb4.Text = table.Rows[k].Cells[2].Value.ToString();
                tb5.Text = table.Rows[k].Cells[3].Value.ToString();
                tb6.Text = table.Rows[k].Cells[5].Value.ToString();
                dtp1.Value = Convert.ToDateTime(table.Rows[k].Cells[1].Value);
                dtp2.Value = Convert.ToDateTime(table.Rows[k].Cells[4].Value);
                tb7.Text = dtp2.Value.Hour.ToString();
                tb8.Text = dtp2.Value.Minute.ToString();
            }
        }
        public void Edit(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6, TextBox tb7, TextBox tb8, DateTimePicker dtp1, DateTime dtp2)
        {
            Persons.DeSerListActivate();
            int k = table.CurrentRow.Index;
            Appointment patient = Persons.people.OfType<Appointment>().ToList()[k];
            patient.Name = tb1.Text;
            patient.LastName = tb2.Text;
            patient.Pathronymic = tb3.Text;
            patient.Disease = tb4.Text;
            patient.Allergy = tb5.Text;
            patient.Procedure = tb6.Text;
            patient.BirthDate = dtp1.Value;
            int hours = int.Parse(tb7.Text);
            int minutes = int.Parse(tb8.Text);
            patient.AppointmentDate = new DateTime(dtp2.Year, dtp2.Month, dtp2.Day, hours, minutes, 0);
            Persons.SerListActivate();
            table.Rows.Clear();
            PatientTable(table, Persons.people);
        }
        public void SecretButton(DataGridView table)
        {
            Persons.DeSerListActivate();
            for (int i = 0; i < Persons.people.Count; i++)
            {
                if (Persons.people[i].ToString() == "Стоматолог" || Persons.people[i].ToString() == "---" || Persons.people[i].ToString() == "")
                {
                    table.Rows.Add(Persons.people[i].LastName + " " + Persons.people[i].Name + " " + Persons.people[i].Pathronymic, Persons.people[i].ToString());
                }
            }
        }
    }
}
