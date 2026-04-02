using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    internal class SpecialityComparer: IComparer<Person>
    {
        
            public int Compare(Person x, Person y)
            {
                if (x is Doctor doctorX && y is Doctor doctorY)
                {
                    return string.Compare(doctorX.Speciality, doctorY.Speciality, StringComparison.OrdinalIgnoreCase);
                }
            else { return 0; }
               
            }
        
    }
}
