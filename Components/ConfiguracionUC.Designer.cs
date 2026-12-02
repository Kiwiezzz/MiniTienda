namespace MiniTienda.Components
{
    partial class ConfiguracionUC
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            flowLayoutPanel1 = new FlowLayoutPanel();
            title = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            txt_Address = new Guna.UI2.WinForms.Guna2TextBox();
            txt_Rif = new Guna.UI2.WinForms.Guna2TextBox();
            txt_Name = new Guna.UI2.WinForms.Guna2TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lbl_Logo2 = new Label();
            btn_Edit1 = new PictureBox();
            btn_Save1 = new PictureBox();
            btn_Edit2 = new PictureBox();
            btn_Save2 = new PictureBox();
            btn_Edit3 = new PictureBox();
            btn_Save3 = new PictureBox();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            guna2ShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btn_Edit1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_Save1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_Edit2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_Save2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_Edit3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_Save3).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(title);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(685, 60);
            flowLayoutPanel1.TabIndex = 21;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title.Location = new Point(30, 30);
            title.Margin = new Padding(30, 30, 3, 0);
            title.Name = "title";
            title.Size = new Size(156, 24);
            title.TabIndex = 1;
            title.Text = "Configuración";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(guna2ShadowPanel1);
            flowLayoutPanel2.Dock = DockStyle.Top;
            flowLayoutPanel2.Location = new Point(0, 60);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(685, 418);
            flowLayoutPanel2.TabIndex = 26;
            // 
            // guna2ShadowPanel1
            // 
            guna2ShadowPanel1.BackColor = Color.Transparent;
            guna2ShadowPanel1.Controls.Add(txt_Address);
            guna2ShadowPanel1.Controls.Add(txt_Rif);
            guna2ShadowPanel1.Controls.Add(txt_Name);
            guna2ShadowPanel1.Controls.Add(label3);
            guna2ShadowPanel1.Controls.Add(label2);
            guna2ShadowPanel1.Controls.Add(label1);
            guna2ShadowPanel1.Controls.Add(lbl_Logo2);
            guna2ShadowPanel1.Controls.Add(btn_Edit1);
            guna2ShadowPanel1.Controls.Add(btn_Save1);
            guna2ShadowPanel1.Controls.Add(btn_Edit2);
            guna2ShadowPanel1.Controls.Add(btn_Save2);
            guna2ShadowPanel1.Controls.Add(btn_Edit3);
            guna2ShadowPanel1.Controls.Add(btn_Save3);
            guna2ShadowPanel1.FillColor = Color.White;
            guna2ShadowPanel1.Location = new Point(20, 10);
            guna2ShadowPanel1.Margin = new Padding(20, 10, 3, 3);
            guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            guna2ShadowPanel1.Radius = 10;
            guna2ShadowPanel1.ShadowColor = Color.Gainsboro;
            guna2ShadowPanel1.ShadowShift = 3;
            guna2ShadowPanel1.Size = new Size(562, 237);
            guna2ShadowPanel1.TabIndex = 5;
            // 
            // txt_Address
            // 
            txt_Address.BorderRadius = 5;
            txt_Address.CustomizableEdges = customizableEdges1;
            txt_Address.DefaultText = "";
            txt_Address.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_Address.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_Address.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_Address.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_Address.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_Address.Font = new Font("Segoe UI", 9F);
            txt_Address.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_Address.Location = new Point(219, 180);
            txt_Address.Margin = new Padding(3, 4, 3, 4);
            txt_Address.Name = "txt_Address";
            txt_Address.PasswordChar = '\0';
            txt_Address.PlaceholderText = "";
            txt_Address.SelectedText = "";
            txt_Address.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txt_Address.Size = new Size(283, 30);
            txt_Address.TabIndex = 18;
            // 
            // txt_Rif
            // 
            txt_Rif.BorderRadius = 5;
            txt_Rif.CustomizableEdges = customizableEdges3;
            txt_Rif.DefaultText = "";
            txt_Rif.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_Rif.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_Rif.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_Rif.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_Rif.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_Rif.Font = new Font("Segoe UI", 9F);
            txt_Rif.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_Rif.Location = new Point(219, 129);
            txt_Rif.Margin = new Padding(3, 4, 3, 4);
            txt_Rif.Name = "txt_Rif";
            txt_Rif.PasswordChar = '\0';
            txt_Rif.PlaceholderText = "";
            txt_Rif.SelectedText = "";
            txt_Rif.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txt_Rif.Size = new Size(283, 30);
            txt_Rif.TabIndex = 17;
            // 
            // txt_Name
            // 
            txt_Name.BorderRadius = 5;
            txt_Name.CustomizableEdges = customizableEdges5;
            txt_Name.DefaultText = "";
            txt_Name.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_Name.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_Name.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_Name.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_Name.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_Name.Font = new Font("Segoe UI", 9F);
            txt_Name.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_Name.Location = new Point(219, 78);
            txt_Name.Margin = new Padding(3, 4, 3, 4);
            txt_Name.Name = "txt_Name";
            txt_Name.PasswordChar = '\0';
            txt_Name.PlaceholderText = "";
            txt_Name.SelectedText = "";
            txt_Name.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txt_Name.Size = new Size(283, 30);
            txt_Name.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlDark;
            label3.Location = new Point(25, 188);
            label3.Margin = new Padding(0, 7, 3, 0);
            label3.Name = "label3";
            label3.Size = new Size(90, 18);
            label3.TabIndex = 7;
            label3.Text = "Dirección:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDark;
            label2.Location = new Point(25, 137);
            label2.Margin = new Padding(0, 7, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(34, 18);
            label2.TabIndex = 6;
            label2.Text = "Rif:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDark;
            label1.Location = new Point(25, 86);
            label1.Margin = new Padding(0, 7, 3, 0);
            label1.Name = "label1";
            label1.Size = new Size(193, 18);
            label1.TabIndex = 5;
            label1.Text = "Nombre de la Empresa:";
            // 
            // lbl_Logo2
            // 
            lbl_Logo2.AutoSize = true;
            lbl_Logo2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Logo2.Location = new Point(25, 37);
            lbl_Logo2.Margin = new Padding(0, 7, 3, 0);
            lbl_Logo2.Name = "lbl_Logo2";
            lbl_Logo2.Size = new Size(172, 18);
            lbl_Logo2.TabIndex = 4;
            lbl_Logo2.Text = "Datos de la Empresa";
            // 
            // btn_Edit1
            // 
            btn_Edit1.BackColor = Color.Transparent;
            btn_Edit1.Cursor = Cursors.Hand;
            btn_Edit1.Image = Properties.Resources.editar;
            btn_Edit1.Location = new Point(508, 78);
            btn_Edit1.Name = "btn_Edit1";
            btn_Edit1.Size = new Size(30, 30);
            btn_Edit1.SizeMode = PictureBoxSizeMode.Zoom;
            btn_Edit1.TabIndex = 21;
            btn_Edit1.TabStop = false;
            btn_Edit1.Click += btn_Edit1_Click;
            // 
            // btn_Save1
            // 
            btn_Save1.BackColor = Color.Transparent;
            btn_Save1.Cursor = Cursors.Hand;
            btn_Save1.Image = Properties.Resources.disco__1_;
            btn_Save1.Location = new Point(508, 78);
            btn_Save1.Name = "btn_Save1";
            btn_Save1.Size = new Size(30, 30);
            btn_Save1.SizeMode = PictureBoxSizeMode.Zoom;
            btn_Save1.TabIndex = 24;
            btn_Save1.TabStop = false;
            btn_Save1.Click += btn_Save1_Click;
            // 
            // btn_Edit2
            // 
            btn_Edit2.BackColor = Color.Transparent;
            btn_Edit2.Cursor = Cursors.Hand;
            btn_Edit2.Image = Properties.Resources.editar;
            btn_Edit2.Location = new Point(508, 129);
            btn_Edit2.Name = "btn_Edit2";
            btn_Edit2.Size = new Size(30, 30);
            btn_Edit2.SizeMode = PictureBoxSizeMode.Zoom;
            btn_Edit2.TabIndex = 22;
            btn_Edit2.TabStop = false;
            btn_Edit2.Click += btn_Edit2_Click;
            // 
            // btn_Save2
            // 
            btn_Save2.BackColor = Color.Transparent;
            btn_Save2.Cursor = Cursors.Hand;
            btn_Save2.Image = Properties.Resources.disco__1_;
            btn_Save2.Location = new Point(508, 129);
            btn_Save2.Name = "btn_Save2";
            btn_Save2.Size = new Size(30, 30);
            btn_Save2.SizeMode = PictureBoxSizeMode.Zoom;
            btn_Save2.TabIndex = 25;
            btn_Save2.TabStop = false;
            btn_Save2.Click += btn_Save2_Click;
            // 
            // btn_Edit3
            // 
            btn_Edit3.BackColor = Color.Transparent;
            btn_Edit3.Cursor = Cursors.Hand;
            btn_Edit3.Image = Properties.Resources.editar;
            btn_Edit3.Location = new Point(508, 180);
            btn_Edit3.Name = "btn_Edit3";
            btn_Edit3.Size = new Size(30, 30);
            btn_Edit3.SizeMode = PictureBoxSizeMode.Zoom;
            btn_Edit3.TabIndex = 23;
            btn_Edit3.TabStop = false;
            btn_Edit3.Click += btn_Edit3_Click;
            // 
            // btn_Save3
            // 
            btn_Save3.BackColor = Color.Transparent;
            btn_Save3.Cursor = Cursors.Hand;
            btn_Save3.Image = Properties.Resources.disco__1_;
            btn_Save3.Location = new Point(508, 180);
            btn_Save3.Name = "btn_Save3";
            btn_Save3.Size = new Size(30, 30);
            btn_Save3.SizeMode = PictureBoxSizeMode.Zoom;
            btn_Save3.TabIndex = 26;
            btn_Save3.TabStop = false;
            btn_Save3.Click += btn_Save3_Click;
            // 
            // ConfiguracionUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 252);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Name = "ConfiguracionUC";
            Size = new Size(685, 678);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            guna2ShadowPanel1.ResumeLayout(false);
            guna2ShadowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btn_Edit1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_Save1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_Edit2).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_Save2).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_Edit3).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_Save3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label title;
        private FlowLayoutPanel flowLayoutPanel2;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private Label lbl_Logo2;
        private Label label3;
        private Label label2;
        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txt_Address;
        private Guna.UI2.WinForms.Guna2TextBox txt_Rif;
        private Guna.UI2.WinForms.Guna2TextBox txt_Name;
        private PictureBox btn_Edit1;
        private PictureBox btn_Save1;
        private PictureBox btn_Edit3;
        private PictureBox btn_Edit2;
        private PictureBox btn_Save2;
        private PictureBox btn_Save3;
    }
}
