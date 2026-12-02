using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class AgregarUsuario : Form
    {
        readonly SessionState sessionState = SessionState.Instance;
        private readonly User? userToModify;

        internal AgregarUsuario(User? _userToModify)
        {
            InitializeComponent();
            userToModify = _userToModify;
        }

        private void AgregarUsuario_Load(object? sender, EventArgs e)
        {
            if (userToModify != null)
            {
                title.Text = "Modificar usuario";
                txt_NombreCom.Text = userToModify.Name;
                txt_Usuario.Text = userToModify.Username;
                lblCont.Text = "Nueva Contraseña:";
                Mssg.Text = "Deje en blanco cualquier campo que no desee modificar.";
            }
        }

        private void button_Add_Click_1(object? sender, EventArgs e)
        {
            bool valid = true;
            string nombre = txt_NombreCom.Text.Trim();
            string usuario = txt_Usuario.Text.Trim();

            if (userToModify == null)
            {
                if (!string.IsNullOrWhiteSpace(nombre))
                    txt_NombreCom.BorderColor = Colores.borderNormal;
                else
                {
                    txt_NombreCom.BorderColor = Colores.borderError;
                    valid = false;
                }

                if (Session.IsUsernameValid(usuario))
                    txt_Usuario.BorderColor = Colores.borderNormal;
                else
                {
                    txt_Usuario.BorderColor = Colores.borderError;
                    valid = false;
                }
            }
            else
            {
                txt_NombreCom.BorderColor = Colores.borderNormal;

                if (string.IsNullOrWhiteSpace(usuario) || Session.IsUsernameValid(usuario))
                    txt_Usuario.BorderColor = Colores.borderNormal;
                else
                {
                    txt_Usuario.BorderColor = Colores.borderError;
                    valid = false;
                }
            }

            if (userToModify != null && string.IsNullOrEmpty(txt_Cont.Text) && string.IsNullOrEmpty(txt_Repite.Text))
            {
                txt_Cont.BorderColor = Colores.borderNormal;
                txt_Repite.BorderColor = Colores.borderNormal;
            }
            else
            {
                if (Session.IsPasswordSecure(txt_Cont.Text))
                    txt_Cont.BorderColor = Colores.borderNormal;
                else
                {
                    txt_Cont.BorderColor = Colores.borderError;
                    valid = false;
                }

                if (Session.IsPasswordSecure(txt_Repite.Text) && txt_Cont.Text == txt_Repite.Text)
                    txt_Repite.BorderColor = Colores.borderNormal;
                else
                {
                    txt_Repite.BorderColor = Colores.borderError;
                    valid = false;
                }
            }

            if (!valid)
                return;

            txt_NombreCom.BorderColor = Colores.borderNormal;
            txt_Usuario.BorderColor = Colores.borderNormal;
            txt_Cont.BorderColor = Colores.borderNormal;
            txt_Repite.BorderColor = Colores.borderNormal;

            try
            {
                if (userToModify == null)
                {
                    User newUser = new User(nombre, usuario, UserRole.user, Session.EncryptPassword(txt_Cont.Text));
                    sessionState.CreateNewUser(newUser);
                    MessageBox.Show("Usuario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    sessionState.ModifyUser(userToModify.Username, usuario, nombre, txt_Cont.Text);
                    MessageBox.Show("Usuario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cerrar_Click(object? sender, EventArgs e)
        {
            bool hasInput =
                !string.IsNullOrWhiteSpace(txt_Usuario.Text) ||
                !string.IsNullOrEmpty(txt_Cont.Text) ||
                !string.IsNullOrEmpty(txt_Repite.Text);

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

        private void txt_NombreCom_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Nombre(e);
        }

        private void txt_Usuario_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Alfanumerico(e);
        }
    }
}
