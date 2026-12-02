using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class Receipt
    {
        int id, clientId, cashierId;
        Cart? cart;

        public int Id => id;
        public int ClientId => clientId;
        public int CashierId => cashierId;
        public Cart? Cart { get => cart; set => cart = value; }

        public Receipt(int _id, int _clientId, int _cashierId)
        {
            id = _id;
            clientId = _clientId;
            cashierId = _cashierId;
        }
    }
}
