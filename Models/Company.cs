using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class Company
    {
        string name = string.Empty;
        string rif = string.Empty;
        string address = string.Empty;

        public string Name { get { return name; } set { name = value; } }
        public string Rif { get { return rif; } set { rif = value; } }
        public string Address { get { return address; } set { address = value; } }
        public Company(string name, string rif, string address)
        {
            Name = name;
            Rif = rif;
            Address = address;
        }
    }
}
