namespace MiniTienda
{
    partial class UsuariosAdminUc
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnl_GridView = new Guna.UI2.WinForms.Guna2ShadowPanel();
            DataGridView_Users = new Guna.UI2.WinForms.Guna2DataGridView();
            panel1 = new Panel();
            guna2TextBox2 = new Guna.UI2.WinForms.Guna2TextBox();
            btn_Add = new Guna.UI2.WinForms.Guna2Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            title = new Label();
            pnl_GridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Users).BeginInit();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_GridView
            // 
            pnl_GridView.BackColor = Color.Transparent;
            pnl_GridView.Controls.Add(DataGridView_Users);
            pnl_GridView.FillColor = Color.White;
            pnl_GridView.Location = new Point(30, 82);
            pnl_GridView.Margin = new Padding(30, 5, 20, 10);
            pnl_GridView.Name = "pnl_GridView";
            pnl_GridView.Radius = 10;
            pnl_GridView.ShadowColor = Color.LightGray;
            pnl_GridView.Size = new Size(585, 309);
            pnl_GridView.TabIndex = 3;
            // 
            // DataGridView_Users
            // 
            DataGridView_Users.AllowUserToAddRows = false;
            DataGridView_Users.AllowUserToDeleteRows = false;
            DataGridView_Users.AllowUserToResizeColumns = false;
            DataGridView_Users.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            DataGridView_Users.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DataGridView_Users.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DataGridView_Users.ColumnHeadersHeight = 18;
            DataGridView_Users.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DataGridView_Users.DefaultCellStyle = dataGridViewCellStyle3;
            DataGridView_Users.GridColor = SystemColors.AppWorkspace;
            DataGridView_Users.Location = new Point(15, 21);
            DataGridView_Users.Name = "DataGridView_Users";
            DataGridView_Users.ReadOnly = true;
            DataGridView_Users.RowHeadersVisible = false;
            DataGridView_Users.RowHeadersWidth = 50;
            DataGridView_Users.Size = new Size(554, 267);
            DataGridView_Users.TabIndex = 0;
            DataGridView_Users.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Users.ThemeStyle.AlternatingRowsStyle.Font = null;
            DataGridView_Users.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            DataGridView_Users.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            DataGridView_Users.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            DataGridView_Users.ThemeStyle.BackColor = Color.White;
            DataGridView_Users.ThemeStyle.GridColor = SystemColors.AppWorkspace;
            DataGridView_Users.ThemeStyle.HeaderStyle.BackColor = Color.Black;
            DataGridView_Users.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            DataGridView_Users.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F);
            DataGridView_Users.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            DataGridView_Users.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            DataGridView_Users.ThemeStyle.HeaderStyle.Height = 18;
            DataGridView_Users.ThemeStyle.ReadOnly = true;
            DataGridView_Users.ThemeStyle.RowsStyle.BackColor = Color.White;
            DataGridView_Users.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DataGridView_Users.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F);
            DataGridView_Users.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            DataGridView_Users.ThemeStyle.RowsStyle.Height = 25;
            DataGridView_Users.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(133, 171, 249);
            DataGridView_Users.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            DataGridView_Users.CellContentClick += DataGridView_Users_CellContentClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(guna2TextBox2);
            panel1.Controls.Add(btn_Add);
            panel1.Location = new Point(30, 404);
            panel1.Name = "panel1";
            panel1.Size = new Size(594, 61);
            panel1.TabIndex = 4;
            // 
            // guna2TextBox2
            // 
            guna2TextBox2.BorderColor = SystemColors.AppWorkspace;
            guna2TextBox2.BorderRadius = 10;
            guna2TextBox2.CustomizableEdges = customizableEdges1;
            guna2TextBox2.DefaultText = "";
            guna2TextBox2.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox2.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox2.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox2.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox2.FillColor = Color.FromArgb(245, 247, 252);
            guna2TextBox2.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox2.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2TextBox2.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox2.IconRight = Properties.Resources.busqueda;
            guna2TextBox2.Location = new Point(5, 13);
            guna2TextBox2.Margin = new Padding(4, 5, 4, 3);
            guna2TextBox2.Name = "guna2TextBox2";
            guna2TextBox2.PasswordChar = '\0';
            guna2TextBox2.PlaceholderForeColor = SystemColors.GrayText;
            guna2TextBox2.PlaceholderText = "Buscar Usuario";
            guna2TextBox2.SelectedText = "";
            guna2TextBox2.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TextBox2.Size = new Size(491, 35);
            guna2TextBox2.TabIndex = 41;
            guna2TextBox2.TextOffset = new Point(20, 0);
            guna2TextBox2.TextChanged += guna2TextBox2_TextChanged;
            // 
            // btn_Add
            // 
            btn_Add.BorderRadius = 10;
            btn_Add.CustomizableEdges = customizableEdges3;
            btn_Add.DisabledState.BorderColor = Color.DarkGray;
            btn_Add.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_Add.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_Add.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_Add.FillColor = Color.FromArgb(72, 129, 255);
            btn_Add.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Add.ForeColor = Color.White;
            btn_Add.Location = new Point(520, 3);
            btn_Add.Margin = new Padding(20, 3, 3, 3);
            btn_Add.Name = "btn_Add";
            btn_Add.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btn_Add.Size = new Size(65, 54);
            btn_Add.TabIndex = 40;
            btn_Add.Text = "+";
            btn_Add.Click += btn_Add_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(title);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(673, 74);
            flowLayoutPanel1.TabIndex = 20;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title.Location = new Point(30, 30);
            title.Margin = new Padding(30, 30, 3, 0);
            title.Name = "title";
            title.Size = new Size(214, 24);
            title.TabIndex = 0;
            title.Text = "Manejo  de Usuarios";
            // 
            // UsuariosAdminUc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 252);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(pnl_GridView);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UsuariosAdminUc";
            Size = new Size(673, 533);
            Load += UC_AdminUsers_Load;
            pnl_GridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DataGridView_Users).EndInit();
            panel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2ShadowPanel pnl_GridView;
		private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Users;
		private Panel panel1;
		private Guna.UI2.WinForms.Guna2Button btn_Add;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label title;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox2;
    }
}
