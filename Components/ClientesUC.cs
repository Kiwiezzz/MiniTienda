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
    public partial class ClientesUC : UserControl
    {
        readonly ClientManager clientManager = ClientManager.Instance;
        int page = 1;
        readonly int pagesize = 10;

        public ClientesUC()
        {
            InitializeComponent();
            DataGridView_Clients.CellClick += DataGridView_Clients_CellClick;
            ShowDataGrid();
            clientManager.OnClientsUpdate += UpdateClients;
            Disposed += (_, _) => clientManager.OnClientsUpdate -= UpdateClients;
        }

        private void DataGridView_Clients_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= DataGridView_Clients.Rows.Count)
                return;

            if (DataGridView_Clients.Rows[e.RowIndex].DataBoundItem is not Client client)
                return;

            var colEditar = DataGridView_Clients.Columns["Editar"];
            var colEliminar = DataGridView_Clients.Columns["Eliminar"];

            if (colEditar != null && e.ColumnIndex == colEditar.Index)
            {
                using AgregarCliente agregarCliente = new AgregarCliente();
                agregarCliente.EditForm(client);
                agregarCliente.ShowDialog(this);
                ShowDataGrid();
            }
            else if (colEliminar != null && e.ColumnIndex == colEliminar.Index)
            {
                if (!DialogoAdmin.EnsureAdminAuthorized())
                    return;

                var result = MessageBox.Show("¿Estás seguro de eliminar este cliente?", "Confirmación de eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    clientManager.RemoveClient(client);
                    ShowDataGrid();
                }
            }
        }

        private List<Client> GetActiveSourceList()
        {
            string filter = input_filter.Text.Trim();
            return filter.Length > 0
                ? clientManager.getClientByFilter(filter).OrderBy(c => c.Id).ToList()
                : clientManager.GetAvailableClients().OrderBy(c => c.Id).ToList();
        }

        private void ShowDataGrid()
        {
            List<Client> source = GetActiveSourceList();
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)source.Count / pagesize));
            if (page > totalPages) page = totalPages;
            if (page < 1) page = 1;

            lblFinalP.Text = totalPages.ToString();
            lblStartP.Text = page.ToString();

            var pagedItems = source.Skip((page - 1) * pagesize).Take(pagesize).ToList();
            DataGridView_Clients.DataSource = new BindingList<Client>(pagedItems);

            if (DataGridView_Clients.Columns["Editar"] == null)
            {
                DataGridViewImageColumn img_Editar = new DataGridViewImageColumn
                {
                    Name = "Editar",
                    HeaderText = "",
                    Image = Properties.Resources.editar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                DataGridView_Clients.Columns.Add(img_Editar);
            }

            if (DataGridView_Clients.Columns["Eliminar"] == null)
            {
                DataGridViewImageColumn img_Eliminar = new DataGridViewImageColumn
                {
                    Name = "Eliminar",
                    HeaderText = "",
                    Image = Properties.Resources.eliminar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                DataGridView_Clients.Columns.Add(img_Eliminar);
            }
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
            using AgregarCliente addClient = new AgregarCliente();
            addClient.ShowDialog(this);
            ShowDataGrid();
        }

        private void txt_IndexSearch_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Int(e);
        }

        private void input_filter_TextChanged(object? sender, EventArgs e)
        {
            page = 1;
            ShowDataGrid();
        }

        private void guna2Button2_Click(object? sender, EventArgs e)
        {
            if (int.TryParse(lblFinalP.Text, out int totalPages) && page < totalPages)
            {
                ++page;
                ShowDataGrid();
            }
        }

        private void guna2Button3_Click(object? sender, EventArgs e)
        {
            if (page > 1)
            {
                --page;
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

        void UpdateClients()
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
