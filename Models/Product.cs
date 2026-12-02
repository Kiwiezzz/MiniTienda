using MiniTienda.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Models
{
    internal class Product
    {
        int id, stock;
        float price;
        string name = string.Empty;
        string type = string.Empty;
        ProductStatus status;
        bool exempt;

        [DisplayName("Código")]
        public int Id { get { return id; } set { id = value; } }

        [DisplayName("Nombre")]
        public string Name { get { return name; } set { name = value; } }

        [DisplayName("Cantidad")]
        public int Stock { get { return stock; } set { stock = value; } }

        [DisplayName("Categoría")]
        public string Type { get { return type; } set { type = value; } }

        [Browsable(false)]
        public ProductStatus Status { get { return status; } set { status = value; } }

        [DisplayName("Precio ($)")]
        public float Price
        {
            get { return price; }
            set { price = (float)Math.Round(value, 2); }
        }

        [DisplayName("Exento IVA")]
        public bool Exempt { get { return exempt; } set { exempt = value; } }

		public Product(int _id, string _name, int _stock, string _type, ProductStatus _status, float _price, bool _exempt)
        {
            id = _id;
            name = _name;
            stock = _stock;
            type = _type;
            status = _status;
            Price = _price;
            exempt = _exempt;
        }

        public Product(Product _product, int _amount)
        {
            id = _product.Id;
            name = _product.name;
            stock = _amount;
            type = _product.Type;
            status = _product.status;
            Price = _product.price;
            exempt = _product.exempt;
        }

        public Product(Product _product)
        {
            id = _product.Id;
            name = _product.name;
            stock = _product.stock;
            type = _product.Type;
            status = _product.status;
            Price = _product.price;
            exempt = _product.exempt;
        }

        public float CalcImporte()
        {
            return (float)Math.Round(stock * price, 2);
        }

        public Product Clone()
        {

            return (Product)this.MemberwiseClone();
        }
    }
}
