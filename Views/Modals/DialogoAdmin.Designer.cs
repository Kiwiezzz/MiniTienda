namespace MiniTienda.Views.Modals
{
    partial class DialogoAdmin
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            btn_Cerrar = new Guna.UI2.WinForms.Guna2ControlBox();
            label1 = new Label();
            txt_CI = new Guna.UI2.WinForms.Guna2TextBox();
            btn_Save = new Guna.UI2.WinForms.Guna2Button();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            panel1.SuspendLayout();
            guna2Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btn_Cerrar);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(490, 33);
            panel1.TabIndex = 1;
            // 
            // btn_Cerrar
            // 
            btn_Cerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_Cerrar.CustomClick = true;
            btn_Cerrar.CustomizableEdges = customizableEdges1;
            btn_Cerrar.FillColor = Color.White;
            btn_Cerrar.ForeColor = Color.FromArgb(94, 148, 255);
            btn_Cerrar.HoverState.FillColor = Color.FromArgb(94, 148, 255);
            btn_Cerrar.HoverState.IconColor = Color.White;
            btn_Cerrar.IconColor = Color.FromArgb(94, 148, 255);
            btn_Cerrar.Location = new Point(445, 0);
            btn_Cerrar.Name = "btn_Cerrar";
            btn_Cerrar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btn_Cerrar.Size = new Size(45, 30);
            btn_Cerrar.TabIndex = 4;
            btn_Cerrar.Click += btn_Cerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 11F);
            label1.Location = new Point(10, 51);
            label1.Name = "label1";
            label1.Size = new Size(470, 17);
            label1.TabIndex = 2;
            label1.Text = "Ingrese clave especial de administrador para validar operación";
            // 
            // txt_CI
            // 
            txt_CI.BorderRadius = 10;
            txt_CI.CustomizableEdges = customizableEdges3;
            txt_CI.DefaultText = "";
            txt_CI.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_CI.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_CI.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_CI.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_CI.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_CI.Font = new Font("Segoe UI", 9F);
            txt_CI.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_CI.Location = new Point(26, 78);
            txt_CI.Name = "txt_CI";
            txt_CI.PasswordChar = '●';
            txt_CI.PlaceholderText = "Contraseña de administrador";
            txt_CI.SelectedText = "";
            txt_CI.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txt_CI.Size = new Size(428, 39);
            txt_CI.TabIndex = 6;
            // 
            // btn_Save
            // 
            btn_Save.BorderRadius = 10;
            btn_Save.CustomizableEdges = customizableEdges5;
            btn_Save.DisabledState.BorderColor = Color.DarkGray;
            btn_Save.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_Save.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_Save.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_Save.FillColor = Color.FromArgb(72, 129, 255);
            btn_Save.Font = new Font("Arial Rounded MT Bold", 12F);
            btn_Save.ForeColor = Color.White;
            btn_Save.Location = new Point(274, 132);
            btn_Save.Name = "btn_Save";
            btn_Save.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btn_Save.Size = new Size(180, 38);
            btn_Save.TabIndex = 7;
            btn_Save.Text = "Continuar";
            btn_Save.Click += btn_Save_Click;
            // 
            // guna2Panel1
            // 
            guna2Panel1.Controls.Add(btn_Save);
            guna2Panel1.Controls.Add(panel1);
            guna2Panel1.Controls.Add(txt_CI);
            guna2Panel1.Controls.Add(label1);
            guna2Panel1.CustomBorderColor = Color.FromArgb(72, 129, 255);
            guna2Panel1.CustomBorderThickness = new Padding(1);
            guna2Panel1.CustomizableEdges = customizableEdges7;
            guna2Panel1.Location = new Point(0, 0);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2Panel1.Size = new Size(492, 195);
            guna2Panel1.TabIndex = 8;
            // 
            // DialogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 252);
            ClientSize = new Size(492, 195);
            Controls.Add(guna2Panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DialogForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DialogForm";
            panel1.ResumeLayout(false);
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2ControlBox btn_Cerrar;
        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txt_CI;
        private Guna.UI2.WinForms.Guna2Button btn_Save;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
    }
}