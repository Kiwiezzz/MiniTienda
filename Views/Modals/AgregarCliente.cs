using MiniTienda.Controllers;
using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Windows.Forms;

namespace MiniTienda.Views.Modals
{
    public partial class AgregarCliente : Form
    {
        readonly ClientManager clientManager = ClientManager.Instance;
        bool editing = false;
        int id;

        public AgregarCliente()
        {
            InitializeComponent();
            btn_Save.Enabled = false;
        }

        internal void EditForm(Client client)
        {
            title.Text = "Editar Cliente";
            txt_Name.Text = client.Name;
            txt_CI.Text = client.Rif;
            txt_Address.Text = client.Address;
            txt_Phone.Text = client.Phone;
            id = client.Id;
            editing = true;
            ValidTxt();
        }

        private void ClientForm_Load(object? sender, EventArgs e)
        {
        }

        private void ValidTxt()
        {
            btn_Save.Enabled =
                !string.IsNullOrWhiteSpace(txt_CI.Text) &&
                !string.IsNullOrWhiteSpace(txt_Name.Text) &&
                !string.IsNullOrWhiteSpace(txt_Address.Text) &&
                !string.IsNullOrWhiteSpace(txt_Phone.Text);
        }

        private void txt_CI_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void txt_Name_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void txt_Email_TextChanged(object? sender, EventArgs e) => ValidTxt();
        private void txt_Phone_TextChanged(object? sender, EventArgs e) => ValidTxt();

        private void btn_Cerrar_Click_1(object? sender, EventArgs e)
        {
            bool hasInput =
                !string.IsNullOrWhiteSpace(txt_CI.Text) ||
                !string.IsNullOrWhiteSpace(txt_Name.Text) ||
                !string.IsNullOrWhiteSpace(txt_Address.Text) ||
                !string.IsNullOrWhiteSpace(txt_Phone.Text);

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

        private void btn_Save_Click_1(object? sender, EventArgs e)
        {
            string name = txt_Name.Text.Trim();
            string rif = txt_CI.Text.Trim().ToUpperInvariant();
            string address = txt_Address.Text.Trim();
            string phone = txt_Phone.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Por favor complete el nombre y la dirección del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TextBoxVerify.IsValidCedulaOrRif(rif))
            {
                MessageBox.Show("Ingrese una Cédula o RIF válido (ej. V12345678 o J123456789).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TextBoxVerify.IsValidPhone(phone))
            {
                MessageBox.Show("Ingrese un número de teléfono válido (entre 7 y 15 dígitos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? excludeId = editing ? id : null;
            if (clientManager.ExistsRif(rif, excludeId))
            {
                MessageBox.Show("Ya existe un cliente registrado con esa Cédula/RIF.", "Cliente duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!editing)
            {
                var client = new Client(clientManager.GetNextAvailableId(), name, rif, address, phone, ClientStatus.Available);
                clientManager.AddClient(client);
            }
            else
            {
                var client = new Client(id, name, rif, address, phone, ClientStatus.Available);
                clientManager.UpdateClient(client);
            }

            Close();
        }

        private void txt_CI_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Cedula(e, txt_CI);
        }

        private void txt_Name_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Nombre(e);
        }

        public void txt_Phone_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Telefono(e);
        }
    }
}
