using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    internal class AllergyCompare:IComparer<Person>
    {
        public int Compare(Person x, Person y)
        {
            if (x is Appointment appX && y is Appointment appY)
            {
                return string.Compare(appX.Allergy, appY.Allergy, StringComparison.OrdinalIgnoreCase);
            }
            else { return 0; }

        }
    }
}
