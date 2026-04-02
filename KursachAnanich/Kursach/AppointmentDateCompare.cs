using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    internal class AppointmentDateCompare: IComparer<Person>
    {
        public int Compare(Person x, Person y)
        {
            if (x is Appointment appX && y is Appointment appY)
            {
                return appX.AppointmentDate.CompareTo(appY.AppointmentDate);
            }
            else { return 0; }

        }
    }
}
