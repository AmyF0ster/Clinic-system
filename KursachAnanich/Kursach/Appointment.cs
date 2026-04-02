using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    public class Appointment : Patient
    {
        static Procedure a = new Procedure();
        DateTime appointmendate;
        public string Procedure { get; set; }
        public DateTime AppointmentDate
        {
            get { return appointmendate; }
            set { appointmendate = value; }
        }
        public Appointment():this("dfd", "fg", "", new DateTime(1999, 3,15), "fdf", "dfrg", new DateTime (2025,1,1), a.Procedure1)
        { }
        public Appointment (string n, string ln, string p, DateTime date1, string dis, string all, DateTime date, string proc):base(n, ln,p,date1, dis, all)
        {
            AppointmentDate = date;
            Procedure = proc;
        }
        public override bool Equals(object obj)
        {
            if (obj is Appointment other)
            {
                return Name == other.Name &&
                       LastName == other.LastName &&
                       Pathronymic == other.Pathronymic &&
                       BirthDate == other.BirthDate &&
                       Disease == other.Disease &&
                       Allergy == other.Allergy &&
                       AppointmentDate == other.AppointmentDate &&
                       Procedure == other.Procedure;
            }
            return false;
        }
    }
}
