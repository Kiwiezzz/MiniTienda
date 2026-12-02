using MiniTienda.Enums;
using System;
using System.Windows.Forms;

namespace MiniTienda.Views.Modals
{
    public partial class DialogoAdmin : Form
    {
        public DialogoAdmin()
        {
            InitializeComponent();
            AcceptButton = btn_Save;
        }

        public static bool EnsureAdminAuthorized()
        {
            var currentUser = SessionState.Instance.CurrentUser;
            if (currentUser != null && currentUser.Role == UserRole.admin)
            {
                return true;
            }

            using var dialog = new DialogoAdmin();
            return dialog.ShowDialog() == DialogResult.OK;
        }

        private void btn_Save_Click(object? sender, EventArgs e)
        {
            if (SessionState.Instance.VerifyAdminPassword(txt_CI.Text))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Clave de administrador incorrecta.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_CI.SelectAll();
                txt_CI.Focus();
            }
        }

        private void btn_Cerrar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
