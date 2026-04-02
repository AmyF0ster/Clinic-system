using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    internal class NameComparer: IComparer<Person>
    {
        public int Compare(Person? x, Person? y)
        {
            if (x == null || y == null)
            { throw new ArgumentException("Значение не null должно быть"); }

            return x.LastName.CompareTo(y.LastName);
        }
    }
}
