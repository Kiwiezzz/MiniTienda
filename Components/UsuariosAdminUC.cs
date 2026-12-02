using MiniTienda.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class UsuariosAdminUc : UserControl
    {
        readonly SessionState S = SessionState.Instance;
        List<MiniTienda.Models.User> currentUsers = new List<MiniTienda.Models.User>();

        public UsuariosAdminUc()
        {
            InitializeComponent();
            DataGridView_Users.CellClick += DataGridView_Users_CellClick;
        }

        private void DataGridView_Users_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= currentUsers.Count)
                return;

            var colEditar = DataGridView_Users.Columns["Editar"];
            var colEliminar = DataGridView_Users.Columns["Eliminar"];
            MiniTienda.Models.User selected = currentUsers[e.RowIndex];

            if (colEditar != null && e.ColumnIndex == colEditar.Index)
            {
                using Form addUserForm = new AgregarUsuario(selected);
                addUserForm.ShowDialog(this);
                RefreshUsersView();
            }
            else if (colEliminar != null && e.ColumnIndex == colEliminar.Index)
            {
                if (S.CurrentUser != null && string.Equals(S.CurrentUser.Username, selected.Username, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("No puede eliminar su propio usuario mientras tiene la sesión activa.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult x = MessageBox.Show(
                    $"¿Está seguro de eliminar al usuario\n{selected.Username} de manera PERMANENTE?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (x == DialogResult.Yes)
                {
                    if (S.DeleteUser(selected.Username))
                    {
                        MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshUsersView();
                    }
                    else
                    {
                        MessageBox.Show("No se puede eliminar al último administrador del sistema.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btn_Add_Click(object? sender, EventArgs e)
        {
            using Form addUserForm = new AgregarUsuario(null);
            addUserForm.ShowDialog(this);
            RefreshUsersView();
        }

        private void UC_AdminUsers_Load(object? sender, EventArgs e)
        {
            ShowUsers();
        }

        public void ShowUsers()
        {
            List<MiniTienda.Models.User> allUsers = S.GetUsers();
            ShowDataGrid(allUsers);
        }

        void ShowDataGrid(List<MiniTienda.Models.User> allUsers)
        {
            currentUsers = allUsers.ToList();
            DataTable table = new DataTable();
            table.Columns.Add("Nombre Completo");
            table.Columns.Add("Usuario");
            table.Columns.Add("Rol de Usuario");

            foreach (var user in allUsers)
            {
                string roleLabel = user.Role switch
                {
                    UserRole.admin => "Administrador",
                    UserRole.user => "Usuario",
                    UserRole.root => "Root",
                    _ => "Usuario"
                };
                table.Rows.Add(user.Name, user.Username, roleLabel);
            }

            DataGridView_Users.DataSource = table;
            DataGridView_Users.AllowUserToAddRows = false;
            DataGridView_Users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridView_Users.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            DataGridView_Users.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DataGridView_Users.RowTemplate.Height = 30;

            if (DataGridView_Users.Columns["Editar"] == null)
            {
                DataGridViewImageColumn img_Editar = new DataGridViewImageColumn
                {
                    Name = "Editar",
                    HeaderText = "",
                    Image = Properties.Resources.editar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                DataGridView_Users.Columns.Add(img_Editar);
            }

            if (DataGridView_Users.Columns["Eliminar"] == null)
            {
                DataGridViewImageColumn img_Eliminar = new DataGridViewImageColumn
                {
                    Name = "Eliminar",
                    HeaderText = "",
                    Image = Properties.Resources.eliminar,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                DataGridView_Users.Columns.Add(img_Eliminar);
            }
        }

        private void RefreshUsersView()
        {
            if (guna2TextBox2.TextLength > 0)
            {
                guna2TextBox2_TextChanged(guna2TextBox2, EventArgs.Empty);
            }
            else
            {
                ShowUsers();
            }
        }

        private void DataGridView_Users_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
        }

        private void guna2TextBox2_TextChanged(object? sender, EventArgs e)
        {
            if (guna2TextBox2.TextLength > 0)
            {
                List<MiniTienda.Models.User> usuarios = S.GetUsers();
                string normalizedFilter = RemoveDiacritics(guna2TextBox2.Text.Trim().ToLowerInvariant());
                var filter = usuarios.Where(p =>
                    RemoveDiacritics(p.Name.ToLowerInvariant()).Contains(normalizedFilter) ||
                    RemoveDiacritics(p.Username.ToLowerInvariant()).Contains(normalizedFilter)
                ).ToList();

                ShowDataGrid(filter);
            }
            else
            {
                ShowUsers();
            }

            static string RemoveDiacritics(string text)
            {
                if (string.IsNullOrEmpty(text)) return text;

                return string.Concat(
                    text.Normalize(NormalizationForm.FormD)
                        .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                ).Normalize(NormalizationForm.FormC);
            }
        }
    }
}
