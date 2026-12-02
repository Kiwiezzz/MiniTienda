namespace MiniTienda.Views
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            pnlLogin = new Panel();
            btn_show = new PictureBox();
            btn_Login = new Button();
            input_password = new Guna.UI2.WinForms.Guna2TextBox();
            label1 = new Label();
            lblTitle = new Label();
            input_name = new Guna.UI2.WinForms.Guna2TextBox();
            btn_hide = new PictureBox();
            folderBrowserDialog1 = new FolderBrowserDialog();
            panel1 = new Panel();
            panel2 = new Panel();
            panel4 = new Panel();
            panel3 = new Panel();
            pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btn_show).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_hide).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.Anchor = AnchorStyles.None;
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(btn_show);
            pnlLogin.Controls.Add(btn_Login);
            pnlLogin.Controls.Add(input_password);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Controls.Add(input_name);
            pnlLogin.Controls.Add(btn_hide);
            pnlLogin.Location = new Point(230, 110);
            pnlLogin.Margin = new Padding(20);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Padding = new Padding(20);
            pnlLogin.Size = new Size(400, 300);
            pnlLogin.TabIndex = 5;
            pnlLogin.Paint += pnlLogin_Paint;
            // 
            // btn_show
            // 
            btn_show.BackColor = Color.Transparent;
            btn_show.Cursor = Cursors.Hand;
            btn_show.Image = Properties.Resources.Show;
            btn_show.Location = new Point(347, 153);
            btn_show.Name = "btn_show";
            btn_show.Size = new Size(30, 30);
            btn_show.SizeMode = PictureBoxSizeMode.StretchImage;
            btn_show.TabIndex = 10;
            btn_show.TabStop = false;
            btn_show.Click += btn_show_Click;
            // 
            // btn_Login
            // 
            btn_Login.BackColor = Color.FromArgb(72, 128, 255);
            btn_Login.Cursor = Cursors.Hand;
            btn_Login.FlatAppearance.BorderSize = 0;
            btn_Login.FlatStyle = FlatStyle.Flat;
            btn_Login.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_Login.ForeColor = Color.White;
            btn_Login.Location = new Point(20, 244);
            btn_Login.Margin = new Padding(0);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(360, 36);
            btn_Login.TabIndex = 9;
            btn_Login.Text = "Entrar";
            btn_Login.UseVisualStyleBackColor = false;
            btn_Login.Click += btn_Login_Click;
            // 
            // input_password
            // 
            input_password.BorderRadius = 8;
            input_password.CustomizableEdges = customizableEdges1;
            input_password.DefaultText = "";
            input_password.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            input_password.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            input_password.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            input_password.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            input_password.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            input_password.Font = new Font("Segoe UI", 9F);
            input_password.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            input_password.Location = new Point(20, 150);
            input_password.Margin = new Padding(3, 4, 3, 4);
            input_password.Name = "input_password";
            input_password.PasswordChar = '●';
            input_password.PlaceholderText = "Contraseña";
            input_password.SelectedText = "";
            input_password.ShadowDecoration.CustomizableEdges = customizableEdges2;
            input_password.Size = new Size(360, 36);
            input_password.TabIndex = 8;
            input_password.TextChanged += input_password_TextChanged;
            input_password.KeyUp += input_password_KeyUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(101, 52);
            label1.Name = "label1";
            label1.Size = new Size(204, 19);
            label1.TabIndex = 7;
            label1.Text = "Ingresa tu usuario y contraseña";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(118, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(165, 32);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Iniciar sesión";
            // 
            // input_name
            // 
            input_name.BorderRadius = 8;
            input_name.CustomizableEdges = customizableEdges3;
            input_name.DefaultText = "";
            input_name.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            input_name.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            input_name.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            input_name.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            input_name.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            input_name.Font = new Font("Segoe UI", 9F);
            input_name.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            input_name.Location = new Point(20, 100);
            input_name.Margin = new Padding(3, 4, 3, 4);
            input_name.Name = "input_name";
            input_name.PasswordChar = '\0';
            input_name.PlaceholderText = "Usuario";
            input_name.SelectedText = "";
            input_name.ShadowDecoration.CustomizableEdges = customizableEdges4;
            input_name.Size = new Size(360, 36);
            input_name.TabIndex = 0;
            input_name.TextChanged += input_name_TextChanged;
            input_name.KeyPress += input_name_KeyPress;
            input_name.KeyUp += input_name_KeyUp;
            // 
            // btn_hide
            // 
            btn_hide.BackColor = Color.Transparent;
            btn_hide.Cursor = Cursors.Hand;
            btn_hide.Image = Properties.Resources.Hide;
            btn_hide.Location = new Point(347, 153);
            btn_hide.Name = "btn_hide";
            btn_hide.Size = new Size(30, 30);
            btn_hide.SizeMode = PictureBoxSizeMode.StretchImage;
            btn_hide.TabIndex = 11;
            btn_hide.TabStop = false;
            btn_hide.Click += btn_hide_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.Oval_3;
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Location = new Point(-69, -63);
            panel1.Name = "panel1";
            panel1.Size = new Size(394, 310);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources.Oval_2;
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Location = new Point(12, 354);
            panel2.Name = "panel2";
            panel2.Size = new Size(338, 259);
            panel2.TabIndex = 7;
            // 
            // panel4
            // 
            panel4.BackgroundImage = Properties.Resources.Oval_3;
            panel4.BackgroundImageLayout = ImageLayout.Zoom;
            panel4.Location = new Point(385, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(526, 310);
            panel4.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackgroundImage = Properties.Resources.Oval_4;
            panel3.BackgroundImageLayout = ImageLayout.Zoom;
            panel3.Location = new Point(590, 423);
            panel3.Name = "panel3";
            panel3.Size = new Size(414, 350);
            panel3.TabIndex = 8;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(72, 128, 255);
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(844, 529);
            Controls.Add(pnlLogin);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel3);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(860, 568);
            MinimumSize = new Size(800, 500);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btn_show).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_hide).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Guna.UI2.WinForms.Guna2TextBox input_name;
        private Label label1;
        private Label lblTitle;
        private FolderBrowserDialog folderBrowserDialog1;
        private Button btn_Login;
        private Guna.UI2.WinForms.Guna2TextBox input_password;
        private PictureBox btn_show;
        private PictureBox btn_hide;
        private Panel panel1;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
    }
}