using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Kursach
{
    public class Person
    {
        string name;
        string lastname;
        string pathronymic;
        DateTime birthdate;
        public static IComparer<Person> SortByName { get; } = new NameComparer();
        public static IComparer<Person> SortBySpeciality { get; } = new SpecialityComparer();
        public static IComparer<Person> SortByBirthDate { get; } = new BirthDateComparer();
        public static IComparer<Person> SortByDisease { get; } = new DiseaseCompare();
        public static IComparer<Person> SortByAllergy { get; } = new AllergyCompare();
        public static IComparer<Person> SortByProcedure { get; } = new ProcedureCompare();
        public static IComparer<Person> SortByAppointmentDay { get; } = new AppointmentDateCompare();
        public string Name
        {
            get { return name; }
            set
            {
                if (value is string) { name = value; }
                else { MessageBox.Show("Введите имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
        public string LastName
        {
            get { return lastname; }
            set
            {
                if (value is string) { lastname = value; }
                else { MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
        public string Pathronymic
        {
            get { return pathronymic; }
            set
            {
                if (value is string) { pathronymic = value; }
                else { MessageBox.Show("Введите отчество", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
        public DateTime BirthDate
        {
            get { return birthdate; }
            set { birthdate= value;}
            
        }
        public Person (): this("NoName", "NoLastName", "NoPathronymic", new DateTime(2000,12,12))
        { }
        public Person (string n, string ln, string p,DateTime date)
        {
            Name = n;
            LastName = ln;
            Pathronymic = p;
            BirthDate = date; 
        }
    }
}
