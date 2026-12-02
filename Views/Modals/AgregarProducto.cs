using MiniTienda.Controllers;
using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace MiniTienda.Views.Modals
{
    public partial class AgregarProducto : Form
    {
        readonly InventoryManager inventoryManager = InventoryManager.Instance;
        bool editing = false;

        public AgregarProducto()
        {
            InitializeComponent();
            btn_Save.Enabled = false;
            label4.Visible = false;
            txt_Code.Visible = false;
        }

        internal void EditForm(Product product)
        {
            title.Text = "Editar Producto";
            txt_Name.Text = product.Name;
            txt_Price.Text = product.Price.ToString("0.##", CultureInfo.InvariantCulture);
            txt_Type.Text = product.Type;
            txt_Code.Text = product.Id.ToString(CultureInfo.InvariantCulture);
            txt_Amount.Text = product.Stock.ToString(CultureInfo.InvariantCulture);
            check_Iva.Checked = product.Exempt;

            label4.Visible = true;
            txt_Code.Visible = true;
            txt_Code.Enabled = false;
            editing = true;
            ValidTxt();
        }

        private void ProductForm_Load(object? sender, EventArgs e)
        {
        }

        private void ValidTxt()
        {
            btn_Save.Enabled =
                !string.IsNullOrWhiteSpace(txt_Name.Text) &&
                !string.IsNullOrWhiteSpace(txt_Price.Text) &&
                !string.IsNullOrWhiteSpace(txt_Type.Text) &&
                !string.IsNullOrWhiteSpace(txt_Amount.Text);
        }

        private void btn_Cerrar_Click(object? sender, EventArgs e)
        {
            bool hasInput =
                !string.IsNullOrWhiteSpace(txt_Name.Text) ||
                !string.IsNullOrWhiteSpace(txt_Code.Text) ||
                !string.IsNullOrWhiteSpace(txt_Price.Text) ||
                !string.IsNullOrWhiteSpace(txt_Type.Text) ||
                !string.IsNullOrWhiteSpace(txt_Amount.Text);

            if (hasInput)
            {
                DialogResult result = MessageBox.Show(
                    "¿Estás seguro de que deseas cerrar esta ventana?",
                    "Confirmación de cierre",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            Close();
        }

        private void btn_Save_Click(object? sender, EventArgs e)
        {
            string name = txt_Name.Text.Trim();
            string type = txt_Type.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Complete el nombre y la categoría del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txt_Amount.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show("Ingrese una cantidad válida (entero mayor o igual a 0).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string normalizedPrice = txt_Price.Text.Trim().Replace(',', '.');
            if (!float.TryParse(normalizedPrice, NumberStyles.Float, CultureInfo.InvariantCulture, out float price) || price < 0f)
            {
                MessageBox.Show("Ingrese un precio válido (mayor o igual a 0).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool exento = check_Iva.Checked;

            if (!editing)
            {
                var product = new Product(inventoryManager.ObtenerNuevoId(), name, stock, type, ProductStatus.Available, price, exento);
                inventoryManager.AddProduct(product);
            }
            else if (int.TryParse(txt_Code.Text, out int code))
            {
                var product = new Product(code, name, stock, type, ProductStatus.Available, price, exento);
                inventoryManager.UpdateProduct(product);
            }

            Close();
        }

        private void txt_Name_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void txt_Code_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void txt_Amount_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void guna2TextBox2_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void guna2TextBox1_TextChanged(object? sender, EventArgs e) => ValidTxt();

        private void txt_Code_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Int(e);
        }

        private void txt_Amount_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Int(e);
        }

        private void txt_Price_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Float(e, txt_Price);
        }
    }
}
