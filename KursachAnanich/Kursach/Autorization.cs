using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
namespace Kursach
{
    public class Autorization
    {
        string password;
        string login;
        string role;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public string Login
        {
            get { return login; }
            set { login = value; }
        }
        public string Role
        {
            get { return role; }
            set { role = value; }
        }
        public Autorization() : this ("dom","1234","user ")
        { }
        public Autorization( string log, string pass, string role)
        {
            Password = pass;
            Login = log;
            Role = role;
        }
        public override bool Equals(object obj)
        {
            if (obj is Autorization other)
            {
                return Login == other.Login &&
                       Password == other.Password &&
                       Role == other.Role;
            }
            return false;
        }
    }
}
