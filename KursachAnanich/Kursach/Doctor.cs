namespace Kursach
{
    [Serializable]
    public class Doctor : Person
    {
        public string Speciality { get; set; }
        public Doctor(string n, string ln, string p, DateTime date, string sp) : base(n, ln, p, date)
        {
            Speciality = sp;
        }
        public Doctor() : this("fg", "frg", "dfxdc", new DateTime(2000, 1, 1), "cf")
        { }
        public override string ToString ()
        {
            return Speciality;
        }
        public override bool Equals(object obj)
        {
            if (obj is Doctor other)
            {
                return Name == other.Name &&
                       LastName == other.LastName &&
                       Pathronymic == other.Pathronymic &&
                       Speciality == other.Speciality &&
                       BirthDate == other.BirthDate;
            }
            return false;
        }
        
    }
}
