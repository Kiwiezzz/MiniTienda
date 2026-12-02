using MiniTienda.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class Client : Person
    {
        int id;
        string phone = string.Empty;
        ClientStatus status;

        [DisplayName("ID")]
        public int Id { get { return id; } }

        [DisplayName("Teléfono")]
        public string Phone { get { return phone; } set { phone = value; } }

        [Browsable(false)]
        public ClientStatus Status { get { return status; } set { status = value; } }

        public Client(int _id, string _name, string _rif, string _address, string _phone, ClientStatus _status) : base(_name, _rif, _address)
        {
            id = _id;
            phone = _phone;
            status = _status;
        }
    }
}
