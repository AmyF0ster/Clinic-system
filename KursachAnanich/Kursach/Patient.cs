using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursach
{
    [Serializable]
    public class Patient : Person
    {
        string disease;
        string allergy;
        public string Disease
        { 
            get { return disease; }
            set {disease = value;}
        }
        public string Allergy
        {
            get { return allergy; }
            set
            { allergy = value;}
        }
        public Patient() : this("Ahsan", "NoLastName","", new DateTime(2000,12,11), "diarrehea", "lactose" )
        { }
        public Patient(string n, string ln, string p,DateTime date, string dis, string al): base (n, ln,p, date)
        {
            Disease = dis;
            Allergy = al;
        }
        public override string ToString()
        {
            return Disease;
        }

    }
}
