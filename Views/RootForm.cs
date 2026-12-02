using MiniTienda.Controllers;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Windows.Forms;

namespace MiniTienda.Views
{
    public partial class RootForm : Form
    {
        readonly SessionState sessionState = SessionState.Instance;
        readonly CompanyManager companyManager = CompanyManager.Instance;

        public RootForm()
        {
            InitializeComponent();
            Company datos = companyManager.GetCompany();
            txt_Company.Text = datos.Name;
            txt_Rif.Text = datos.Rif;
            txt_Address.Text = datos.Address;
        }

        private void btn_Login_Click(object? sender, EventArgs e)
        {
            bool valid = true;
            string name = input_name.Text.Trim();
            string password = input_password.Text;
            string confirmPassword = input_confirm_password.Text;
            string username = input_username.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                input_name.BorderColor = Colores.borderError;
                valid = false;
            }

            if (!Session.IsUsernameValid(username))
            {
                input_username.BorderColor = Colores.borderError;
                valid = false;
            }

            if (!Session.IsPasswordSecure(password))
            {
                input_password.BorderColor = Colores.borderError;
                valid = false;
            }

            if (!Session.IsPasswordSecure(confirmPassword) || password != confirmPassword)
            {
                input_confirm_password.BorderColor = Colores.borderError;
                valid = false;
            }

            if (valid)
            {
                try
                {
                    string hashPassword = Session.EncryptPassword(password);
                    User newUser = new User(name, username, Enums.UserRole.admin, hashPassword);
                    sessionState.CreateNewUser(newUser);
                    MessageBox.Show("Usuario Administrador creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void input_username_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Alfanumerico(e);
        }

        private void input_name_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Nombre(e);
        }

        private void input_name_TextChanged(object? sender, EventArgs e)
        {
            input_name.BorderColor = Colores.borderNormal;
        }

        private void input_username_TextChanged(object? sender, EventArgs e)
        {
            input_username.BorderColor = Colores.borderNormal;
        }

        private void input_password_TextChanged(object? sender, EventArgs e)
        {
            input_password.BorderColor = Colores.borderNormal;
        }

        private void guna2TextBox1_TextChanged(object? sender, EventArgs e)
        {
            input_confirm_password.BorderColor = Colores.borderNormal;
        }

        private void btn_Save_Click(object? sender, EventArgs e)
        {
            string name = txt_Company.Text.Trim();
            string rif = txt_Rif.Text.Trim().ToUpperInvariant();
            string address = txt_Address.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("El nombre y la dirección de la empresa no pueden estar vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TextBoxVerify.IsValidCedulaOrRif(rif))
            {
                MessageBox.Show("Ingrese un RIF válido para la empresa (ej. J123456789).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Company companyAux = new Company(name, rif, address);
            companyManager.EditCompany(companyAux);
            MessageBox.Show("Datos de la empresa guardados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}
