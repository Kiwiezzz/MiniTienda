using MiniTienda.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class Person
    {
        string name = string.Empty;
        string rif = string.Empty;
        string address = string.Empty;

        [DisplayName("Nombre")]
        public string Name { get { return name; } set { name = value; } }

        [DisplayName("Cédula / RIF")]
        public string Rif { get { return rif; } set { rif = value; } }

        [DisplayName("Dirección")]
        public string Address { get { return address; } set { address = value; } }


        public Person(string _name, string _rif, string _address)
        {
            name = _name;
            rif = _rif;
            address = _address;
        }

        public Person(string _name)
        {
            name = _name;
            rif = "";
            address = "";
        }

        public virtual void UpdateData()
        {

        }
    }
}
