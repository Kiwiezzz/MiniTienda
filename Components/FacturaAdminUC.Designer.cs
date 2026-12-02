namespace MiniTienda
{
    partial class FacturaAdminUC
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
            DataGridView_Facturas = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2TextBox2 = new Guna.UI2.WinForms.Guna2TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            title = new Label();
            btn_Refresh = new Guna.UI2.WinForms.Guna2Button();
            pnl_GridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Facturas).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_GridView
            // 
            pnl_GridView.BackColor = Color.Transparent;
            pnl_GridView.Controls.Add(DataGridView_Facturas);
            pnl_GridView.FillColor = Color.White;
            pnl_GridView.Location = new Point(30, 158);
            pnl_GridView.Margin = new Padding(30, 5, 20, 10);
            pnl_GridView.Name = "pnl_GridView";
            pnl_GridView.Radius = 10;
            pnl_GridView.ShadowColor = Color.LightGray;
            pnl_GridView.Size = new Size(602, 323);
            pnl_GridView.TabIndex = 4;
            // 
            // DataGridView_Facturas
            // 
            DataGridView_Facturas.AllowUserToAddRows = false;
            DataGridView_Facturas.AllowUserToDeleteRows = false;
            DataGridView_Facturas.AllowUserToResizeColumns = false;
            DataGridView_Facturas.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            DataGridView_Facturas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DataGridView_Facturas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DataGridView_Facturas.ColumnHeadersHeight = 30;
            DataGridView_Facturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Arial Rounded MT Bold", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DataGridView_Facturas.DefaultCellStyle = dataGridViewCellStyle3;
            DataGridView_Facturas.GridColor = SystemColors.AppWorkspace;
            DataGridView_Facturas.Location = new Point(31, 28);
            DataGridView_Facturas.Name = "DataGridView_Facturas";
            DataGridView_Facturas.ReadOnly = true;
            DataGridView_Facturas.RowHeadersVisible = false;
            DataGridView_Facturas.RowHeadersWidth = 50;
            DataGridView_Facturas.Size = new Size(543, 267);
            DataGridView_Facturas.TabIndex = 1;
            DataGridView_Facturas.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Facturas.ThemeStyle.AlternatingRowsStyle.Font = null;
            DataGridView_Facturas.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            DataGridView_Facturas.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            DataGridView_Facturas.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            DataGridView_Facturas.ThemeStyle.BackColor = Color.White;
            DataGridView_Facturas.ThemeStyle.GridColor = SystemColors.AppWorkspace;
            DataGridView_Facturas.ThemeStyle.HeaderStyle.BackColor = Color.Black;
            DataGridView_Facturas.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            DataGridView_Facturas.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F);
            DataGridView_Facturas.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            DataGridView_Facturas.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            DataGridView_Facturas.ThemeStyle.HeaderStyle.Height = 30;
            DataGridView_Facturas.ThemeStyle.ReadOnly = true;
            DataGridView_Facturas.ThemeStyle.RowsStyle.BackColor = Color.White;
            DataGridView_Facturas.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DataGridView_Facturas.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F);
            DataGridView_Facturas.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            DataGridView_Facturas.ThemeStyle.RowsStyle.Height = 25;
            DataGridView_Facturas.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(133, 171, 249);
            DataGridView_Facturas.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            DataGridView_Facturas.CellContentClick += DataGridView_Facturas_CellContentClick;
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
            guna2TextBox2.Location = new Point(30, 106);
            guna2TextBox2.Margin = new Padding(4, 5, 4, 3);
            guna2TextBox2.Name = "guna2TextBox2";
            guna2TextBox2.PasswordChar = '\0';
            guna2TextBox2.PlaceholderForeColor = SystemColors.GrayText;
            guna2TextBox2.PlaceholderText = "Buscar Factura por Nombre";
            guna2TextBox2.SelectedText = "";
            guna2TextBox2.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TextBox2.Size = new Size(319, 35);
            guna2TextBox2.TabIndex = 42;
            guna2TextBox2.TextOffset = new Point(20, 0);
            guna2TextBox2.TextChanged += guna2TextBox2_TextChanged;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(title);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(673, 74);
            flowLayoutPanel1.TabIndex = 43;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title.Location = new Point(30, 30);
            title.Margin = new Padding(30, 30, 3, 0);
            title.Name = "title";
            title.Size = new Size(220, 24);
            title.TabIndex = 0;
            title.Text = "Historial de Facturas";
            // 
            // btn_Refresh
            // 
            btn_Refresh.BorderRadius = 10;
            btn_Refresh.CustomizableEdges = customizableEdges3;
            btn_Refresh.DisabledState.BorderColor = Color.DarkGray;
            btn_Refresh.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_Refresh.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_Refresh.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_Refresh.FillColor = Color.FromArgb(72, 129, 255);
            btn_Refresh.Font = new Font("Arial Rounded MT Bold", 12F);
            btn_Refresh.ForeColor = Color.White;
            btn_Refresh.Location = new Point(370, 106);
            btn_Refresh.Name = "btn_Refresh";
            btn_Refresh.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btn_Refresh.Size = new Size(154, 35);
            btn_Refresh.TabIndex = 44;
            btn_Refresh.Text = "Actualizar";
            btn_Refresh.Click += btn_Refresh_Click;
            // 
            // FacturaAdminUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 252);
            Controls.Add(btn_Refresh);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(guna2TextBox2);
            Controls.Add(pnl_GridView);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FacturaAdminUC";
            Size = new Size(673, 533);
            pnl_GridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DataGridView_Facturas).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2ShadowPanel pnl_GridView;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label title;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Facturas;
        private Guna.UI2.WinForms.Guna2Button btn_Refresh;
    }
}
