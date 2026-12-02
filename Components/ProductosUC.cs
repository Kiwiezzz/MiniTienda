using MiniTienda.Controllers;
using MiniTienda.Models;
using MiniTienda.Utilities;
using MiniTienda.Views.Modals;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class ProductosUC : UserControl
    {
        readonly InventoryManager inventoryManager = InventoryManager.Instance;
        int page = 1;
        readonly int pagesize = 8;

        public ProductosUC()
        {
            InitializeComponent();
            DataGridView_Products.CellFormatting += DataGridView_Products_CellFormatting;
            DataGridView_Products.CellClick += DataGridView_Products_CellClick;
            ShowDataGrid();
            inventoryManager.OnProductsUpdate += UpdateDataGridView;
            Disposed += (_, _) => inventoryManager.OnProductsUpdate -= UpdateDataGridView;
        }

        private void DataGridView_Products_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= DataGridView_Products.Columns.Count)
                return;

            if (DataGridView_Products.Columns[e.ColumnIndex].Name == "Disponibilidad" &&
                e.RowIndex < DataGridView_Products.Rows.Count &&
                DataGridView_Products.Rows[e.RowIndex].DataBoundItem is Product product)
            {
                int stock = product.Stock;
                e.Value = stock == 0 ? "Agotado" : (stock < 20 ? "Limitado" : "Optimo");
                e.FormattingApplied = true;
            }
        }

        private void DataGridView_Products_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= DataGridView_Products.Rows.Count)
                return;

            if (DataGridView_Products.Rows[e.RowIndex].DataBoundItem is not Product product)
                return;

            var colEditar = DataGridView_Products.Columns["Editar"];
            var colEliminar = DataGridView_Products.Columns["Eliminar"];

            if (colEditar != null && e.ColumnIndex == colEditar.Index)
            {
                if (!DialogoAdmin.EnsureAdminAuthorized())
                    return;

                using AgregarProducto agregarProducto = new AgregarProducto();
                agregarProducto.EditForm(product);
                agregarProducto.ShowDialog(this);
                ShowDataGrid();
            }
            else if (colEliminar != null && e.ColumnIndex == colEliminar.Index)
            {
                if (!DialogoAdmin.EnsureAdminAuthorized())
                    return;

                var result = MessageBox.Show("¿Estás seguro de eliminar este producto?", "Confirmación de eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    inventoryManager.RemoveProduct(product);
                    ShowDataGrid();
                }
            }
        }

        private List<Product> GetActiveSourceList()
        {
            string filter = input_filter.Text.Trim();
            return filter.Length > 0
                ? inventoryManager.getProductByFilter(filter).OrderBy(p => p.Id).ToList()
                : inventoryManager.GetAvailableProducts().OrderBy(p => p.Id).ToList();
        }

        private void ShowDataGrid()
        {
            List<Product> source = GetActiveSourceList();
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)source.Count / pagesize));
            if (page > totalPages) page = totalPages;
            if (page < 1) page = 1;

            lblFinalP.Text = totalPages.ToString();
            lblStartP.Text = page.ToString();

            var pagedItems = source.Skip((page - 1) * pagesize).Take(pagesize).ToList();
            DataGridView_Products.DataSource = new BindingList<Product>(pagedItems);

            if (DataGridView_Products.Columns["Disponibilidad"] == null)
            {
                DataGridViewTextBoxColumn disponibilidad = new DataGridViewTextBoxColumn
                {
                    HeaderText = "Disponibilidad",
                    Name = "Disponibilidad"
                };
                DataGridView_Products.Columns.Add(disponibilidad);
            }

            if (DataGridView_Products.Columns["Editar"] == null)
            {
                DataGridViewImageColumn img_Editar = new DataGridViewImageColumn
                {
                    Name = "Editar",
                    HeaderText = "",
                    Image = Properties.Resources.editar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                DataGridView_Products.Columns.Add(img_Editar);
            }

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

        public void input_filter_TextChange(object? sender, EventArgs e)
        {
            page = 1;
            ShowDataGrid();
        }

        bool searchExpanded = false;
        private void SearchTransition_Tick(object? sender, EventArgs e)
        {
            searchExpanded = !searchExpanded;
            txt_IndexSearch.Visible = searchExpanded;
            SearchTransition.Stop();
        }

        private void btn_IndexSearch_Click_1(object? sender, EventArgs e)
        {
            SearchTransition.Start();
        }

        private void btn_Add_Click(object? sender, EventArgs e)
        {
            if (!DialogoAdmin.EnsureAdminAuthorized())
                return;

            using AgregarProducto productForm = new AgregarProducto();
            productForm.ShowDialog(this);
            ShowDataGrid();
        }

        private void guna2Button3_Click(object? sender, EventArgs e)
        {
            if (page > 1)
            {
                --page;
                ShowDataGrid();
            }
        }

        private void guna2Button2_Click(object? sender, EventArgs e)
        {
            if (int.TryParse(lblFinalP.Text, out int totalPages) && page < totalPages)
            {
                ++page;
                ShowDataGrid();
            }
        }

        private void txt_IndexSearch_TextChanged(object? sender, EventArgs e)
        {
            if (txt_IndexSearch.Text.Length > 0 &&
                int.TryParse(txt_IndexSearch.Text, out int targetPage) &&
                int.TryParse(lblFinalP.Text, out int totalPages) &&
                targetPage >= 1 && targetPage <= totalPages)
            {
                page = targetPage;
                ShowDataGrid();
            }
        }

        private void txt_IndexSearch_KeyPress_1(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Int(e);
        }

        private void DataGridView_Products_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
        }

        private void UpdateDataGridView()
        {
            if (IsDisposed || Disposing) return;
            ShowDataGrid();
        }

        private void guna2Button1_Click(object? sender, EventArgs e)
        {
            ShowDataGrid();
        }
    }
}
