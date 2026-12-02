using MiniTienda.Utilities;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniTienda.Views
{
    public partial class LoginForm : Form
    {
        readonly SessionState sessionState = SessionState.Instance;
        int root = 0;
        bool tryRoot = false;

        public LoginForm()
        {
            InitializeComponent();
            KeyDown += RootShortcut;
            KeyPreview = true;

            SessionState.Instance.OnSessionChange += OnEstadoUsuarioCambiado;
            ActualizarVisibilidadFormulario();
        }

        private void OnEstadoUsuarioCambiado()
        {
            ActualizarVisibilidadFormulario();
        }

        private void ResetPasswordVisibility()
        {
            btn_show.BringToFront();
            input_password.PasswordChar = '●';
        }

        private void ActualizarVisibilidadFormulario()
        {
            if (IsDisposed || Disposing) return;

            if (sessionState.IsLogged)
            {
                Hide();
            }
            else
            {
                ResetPasswordVisibility();
                Show();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SessionState.Instance.OnSessionChange -= OnEstadoUsuarioCambiado;
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void RootShortcut(object? sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                Keys k = e.KeyCode;
                if (k == Keys.ControlKey || k == Keys.LControlKey || k == Keys.RControlKey)
                    return;

                if (k == Keys.R && root == 0) root = 1;
                else if (k == Keys.O && root == 1) root = 2;
                else if (k == Keys.O && root == 2) root = 3;
                else if (k == Keys.T && root == 3)
                {
                    root = 4;
                    tryRoot = true;
                }
                else
                {
                    root = 0;
                    tryRoot = false;
                }
            }
        }

        private void pnlLogin_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel || panel.Width <= 0 || panel.Height <= 0)
                return;

            int cornerRadius = 16;
            using GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90);
            path.AddArc(panel.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90);
            path.AddArc(panel.Width - cornerRadius, panel.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90);
            path.AddArc(0, panel.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90);
            path.CloseFigure();

            Region? oldRegion = panel.Region;
            panel.Region = new Region(path);
            oldRegion?.Dispose();

            using Pen pen = new Pen(Color.Gray, 1);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawPath(pen, path);
        }

        private void btn_show_Click(object? sender, EventArgs e)
        {
            btn_hide.BringToFront();
            input_password.PasswordChar = '\0';
        }

        private void btn_hide_Click(object? sender, EventArgs e)
        {
            ResetPasswordVisibility();
        }

        private void btn_Login_Click(object? sender, EventArgs e)
        {
            PresionarEntrar();
        }

        private void input_name_TextChanged(object? sender, EventArgs e)
        {
            input_password.BorderColor = input_name.BorderColor = Color.FromArgb(213, 218, 223);
        }

        private void input_password_TextChanged(object? sender, EventArgs e)
        {
            input_password.BorderColor = input_name.BorderColor = Color.FromArgb(213, 218, 223);
        }

        private void input_name_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBoxVerify.Alfanumerico(e);
        }

        private void input_name_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                input_password.Focus();
        }

        private void input_password_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                PresionarEntrar();
        }

        private void PresionarEntrar()
        {
            string username = input_name.Text.Trim();
            string password = input_password.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                if (username.Length == 0) input_name.BorderColor = Color.FromArgb(255, 128, 128);
                if (password.Length == 0) input_password.BorderColor = Color.FromArgb(255, 128, 128);
                return;
            }

            if (tryRoot && Session.VerifyRootCredentials(username, password))
            {
                tryRoot = false;
                root = 0;
                input_name.Text = string.Empty;
                input_password.Text = string.Empty;
                ResetPasswordVisibility();

                using RootForm rootForm = new RootForm();
                rootForm.ShowDialog(this);
            }
            else
            {
                tryRoot = false;
                root = 0;
                bool res = sessionState.Login(username, password);
                if (res)
                {
                    input_name.Text = string.Empty;
                    input_password.Text = string.Empty;
                    ResetPasswordVisibility();

                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                }
                else
                {
                    input_password.BorderColor = input_name.BorderColor = Color.FromArgb(255, 128, 128);
                    MessageBox.Show("Usuario o Contraseña Incorrectos", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
