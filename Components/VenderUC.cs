using MiniTienda.Controllers;
using MiniTienda.Models;
using MiniTienda.Utilities;
using MiniTienda.Views.Modals;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class VenderUC : UserControl
    {
        readonly CartManager cartManager = CartManager.Instance;
        readonly InventoryManager inventoryManager = InventoryManager.Instance;
        bool _updatingCheckboxes;

        public VenderUC()
        {
            InitializeComponent();
            btn_Add.Enabled = false;
            DataGridView_Products.DataError += DataGridView_Products_DataError;
            DataGridView_Products.CellClick += DataGridView_Products_CellClick;

            SyncStateFromCart();
            ShowDataGrid();
        }

        private void SyncStateFromCart()
        {
            _updatingCheckboxes = true;
            try
            {
                guna2CheckBox4.Checked = cartManager.InBolivares;
                guna2CheckBox3.Checked = !cartManager.InBolivares;
                guna2CheckBox2.Checked = cartManager.IsSpecialClient;
                guna2CheckBox1.Checked = cartManager.ApplyTaxRetention;
            }
            finally
            {
                _updatingCheckboxes = false;
            }

            UpdateSubtotalLabel();
        }

        private void UpdateSubtotalLabel()
        {
            lbl_Subtotal.Text = $"{cartManager.CurrencySymbol} {cartManager.Subtotal:F2}";
        }

        private void DataGridView_Products_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void DataGridView_Products_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            var colEliminar = DataGridView_Products.Columns["Eliminar"];
            if (colEliminar == null || e.RowIndex < 0 || e.ColumnIndex != colEliminar.Index)
                return;

            var result = MessageBox.Show("¿Estás seguro de eliminar este producto?", "Confirmación de eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes && DataGridView_Products.Rows[e.RowIndex].DataBoundItem is Product product)
            {
                cartManager.RemoveProduct(product);
                ShowDataGrid();
                UpdateSubtotalLabel();
            }
        }

        void ShowDataGrid()
        {
            DataGridView_Products.DataSource = new BindingList<Product>(cartManager.GetProducts());

            if (DataGridView_Products.Columns["Eliminar"] == null)
            {
                DataGridViewImageColumn img_Eliminar = new DataGridViewImageColumn
                {
                    Name = "Eliminar",
                    HeaderText = "",
                    Image = Properties.Resources.eliminar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                DataGridView_Products.Columns.Add(img_Eliminar);
            }
        }

        private void ValidTxt()
        {
            btn_Add.Enabled =
                !string.IsNullOrWhiteSpace(txt_Code.Text) &&
                !string.IsNullOrWhiteSpace(txt_Amount.Text);
        }

        private void txt_Code_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void txt_Amount_TextChanged(object? sender, EventArgs e) => ValidTxt();

        private void btn_Add_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txt_Code.Text.Trim(), out int id) || id <= 0)
            {
                MessageBox.Show("Ingrese un código de producto válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txt_Amount.Text.Trim(), out int amount) || amount <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product? product = inventoryManager.GetProductById(id);
            if (product != null)
            {
                var existingInCart = cartManager.SearchInCart(product.Id);
                int alreadyInCart = existingInCart?.Stock ?? 0;
                int remainingStock = product.Stock - alreadyInCart;

                if (remainingStock >= amount)
                {
                    Product toAdd = product.Clone();
                    toAdd.Stock = amount;
                    cartManager.AddProduct(toAdd);
                    ShowDataGrid();
                    UpdateSubtotalLabel();
                }
                else
                {
                    MessageBox.Show("No hay suficientes productos en inventario.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            txt_Amount.Text = string.Empty;
            txt_Code.Text = string.Empty;
        }

        private void lbl_Dollar_Click(object? sender, EventArgs e)
        {
        }

        private void guna2CheckBox3_CheckedChanged(object? sender, EventArgs e)
        {
            if (_updatingCheckboxes) return;

            _updatingCheckboxes = true;
            try
            {
                if (guna2CheckBox3.Checked)
                {
                    guna2CheckBox4.Checked = false;
                    cartManager.ConvertToDollars();
                }
                else if (!guna2CheckBox4.Checked)
                {
                    // Mantener al menos una moneda seleccionada
                    guna2CheckBox3.Checked = true;
                }
            }
            finally
            {
                _updatingCheckboxes = false;
            }

            UpdateSubtotalLabel();
        }

        private void guna2CheckBox4_CheckedChanged(object? sender, EventArgs e)
        {
            if (_updatingCheckboxes) return;

            _updatingCheckboxes = true;
            try
            {
                if (guna2CheckBox4.Checked)
                {
                    if (cartManager.ConvertToBs())
                    {
                        guna2CheckBox3.Checked = false;
                    }
                    else
                    {
                        guna2CheckBox4.Checked = false;
                        guna2CheckBox3.Checked = true;
                        MessageBox.Show("No hay una tasa de cambio válida configurada. Actualice la tasa en Inicio antes de cobrar en Bolívares.", "Tasa no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    guna2CheckBox3.Checked = true;
                    cartManager.ConvertToDollars();
                }
            }
            finally
            {
                _updatingCheckboxes = false;
            }

            UpdateSubtotalLabel();
        }

        private void guna2CheckBox2_CheckedChanged(object? sender, EventArgs e)
        {
            if (_updatingCheckboxes) return;

            _updatingCheckboxes = true;
            try
            {
                if (guna2CheckBox2.Checked)
                {
                    guna2CheckBox1.Checked = true;
                }
                cartManager.SetTaxOptions(guna2CheckBox2.Checked, guna2CheckBox1.Checked);
            }
            finally
            {
                _updatingCheckboxes = false;
            }

            UpdateSubtotalLabel();
        }

        private void guna2CheckBox1_CheckedChanged(object? sender, EventArgs e)
        {
            if (_updatingCheckboxes) return;
            cartManager.SetTaxOptions(guna2CheckBox2.Checked, guna2CheckBox1.Checked);
            UpdateSubtotalLabel();
        }

        private void txt_Code_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Int(e);
        }

        private void txt_Amount_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Int(e);
        }

        private void btnContinuar_Click(object? sender, EventArgs e)
        {
            if (cartManager.GetProducts().Count > 0)
            {
                using Facturar facturar = new Facturar();
                facturar.ShowDialog(this);
            }

            LimpiarVenta();
        }

        private void LimpiarVenta()
        {
            if (cartManager.Clean)
            {
                ShowDataGrid();
                txt_Amount.Text = string.Empty;
                txt_Code.Text = string.Empty;
                btn_Add.Enabled = false;
                SyncStateFromCart();
            }
            else
            {
                ShowDataGrid();
                SyncStateFromCart();
            }

            txt_Code.Focus();
            txt_Code.SelectionStart = txt_Code.Text.Length;
        }
    }
}
