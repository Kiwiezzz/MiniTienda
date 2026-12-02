using MiniTienda.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class User : Person
    {
        string username, password;
        UserRole role;
        public string Username { get { return username; } set { username = value; } }
        public UserRole Role { get { return role; } set { role = value; } }
        public string Password { get { return password; } set { password = value; } }


        public User(string _name, string _username, UserRole _role, string _password) : base(_name)
        {
            //name = _name;
            username = _username;
            role = _role;
            password = _password;
        }
    }
}
