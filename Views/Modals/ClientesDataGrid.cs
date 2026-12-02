using MiniTienda.Controllers;
using MiniTienda.Models;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MiniTienda.Views.Modals
{
    public partial class ClientesDataGrid : Form
    {
        readonly ClientManager clientManager = ClientManager.Instance;
        readonly CartManager cartManager = CartManager.Instance;

        public ClientesDataGrid()
        {
            InitializeComponent();
            ShowDataGrid();
        }

        private void ShowDataGrid()
        {
            DataGridView_Clients.DataSource = new BindingList<Client>(clientManager.GetAvailableClients());
        }

        private void DataGridView_Clients_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= DataGridView_Clients.Rows.Count)
                return;

            try
            {
                if (DataGridView_Clients.Rows[e.RowIndex].DataBoundItem is Client selectedClient)
                {
                    cartManager.SetClient(selectedClient.Id);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
