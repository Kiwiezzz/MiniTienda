using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class Cart
    {
        public List<Product> Products { get; } = new List<Product>();
    }
}
