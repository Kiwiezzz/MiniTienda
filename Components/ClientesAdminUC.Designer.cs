namespace MiniTienda
{
    partial class ClientesAdminUC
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
			pnl_List = new FlowLayoutPanel();
			guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
			btn_Overwrite = new Guna.UI2.WinForms.Guna2Button();
			label1 = new Label();
			guna2ShadowPanel2 = new Guna.UI2.WinForms.Guna2ShadowPanel();
			btn_Export = new Guna.UI2.WinForms.Guna2Button();
			label2 = new Label();
			flowLayoutPanel1 = new FlowLayoutPanel();
			title = new Label();
			pnl_List.SuspendLayout();
			guna2ShadowPanel1.SuspendLayout();
			guna2ShadowPanel2.SuspendLayout();
			flowLayoutPanel1.SuspendLayout();
			SuspendLayout();
			// 
			// pnl_List
			// 
			pnl_List.Controls.Add(guna2ShadowPanel1);
			pnl_List.Controls.Add(guna2ShadowPanel2);
			pnl_List.Dock = DockStyle.Top;
			pnl_List.Location = new Point(0, 74);
			pnl_List.Margin = new Padding(5, 0, 0, 0);
			pnl_List.Name = "pnl_List";
			pnl_List.Size = new Size(673, 258);
			pnl_List.TabIndex = 23;
			// 
			// guna2ShadowPanel1
			// 
			guna2ShadowPanel1.BackColor = Color.Transparent;
			guna2ShadowPanel1.Controls.Add(btn_Overwrite);
			guna2ShadowPanel1.Controls.Add(label1);
			guna2ShadowPanel1.FillColor = Color.White;
			guna2ShadowPanel1.Location = new Point(44, 15);
			guna2ShadowPanel1.Margin = new Padding(44, 15, 0, 0);
			guna2ShadowPanel1.Name = "guna2ShadowPanel1";
			guna2ShadowPanel1.Radius = 10;
			guna2ShadowPanel1.ShadowColor = Color.LightGray;
			guna2ShadowPanel1.Size = new Size(261, 211);
			guna2ShadowPanel1.TabIndex = 0;
			// 
			// btn_Overwrite
			// 
			btn_Overwrite.BorderRadius = 10;
			btn_Overwrite.CustomizableEdges = customizableEdges1;
			btn_Overwrite.DisabledState.BorderColor = Color.DarkGray;
			btn_Overwrite.DisabledState.CustomBorderColor = Color.DarkGray;
			btn_Overwrite.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
			btn_Overwrite.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
			btn_Overwrite.FillColor = Color.FromArgb(72, 129, 255);
			btn_Overwrite.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btn_Overwrite.ForeColor = Color.White;
			btn_Overwrite.Image = Properties.Resources.descargar;
			btn_Overwrite.ImageSize = new Size(50, 50);
			btn_Overwrite.Location = new Point(71, 94);
			btn_Overwrite.Margin = new Padding(20, 3, 3, 3);
			btn_Overwrite.Name = "btn_Overwrite";
			btn_Overwrite.ShadowDecoration.CustomizableEdges = customizableEdges2;
			btn_Overwrite.Size = new Size(122, 85);
			btn_Overwrite.TabIndex = 41;
			btn_Overwrite.Click += btn_Overwrite_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.Location = new Point(41, 42);
			label1.Margin = new Padding(30, 30, 3, 0);
			label1.Name = "label1";
			label1.Size = new Size(183, 24);
			label1.TabIndex = 1;
			label1.Text = "Importar Archivo";
			// 
			// guna2ShadowPanel2
			// 
			guna2ShadowPanel2.BackColor = Color.Transparent;
			guna2ShadowPanel2.Controls.Add(btn_Export);
			guna2ShadowPanel2.Controls.Add(label2);
			guna2ShadowPanel2.FillColor = Color.White;
			guna2ShadowPanel2.Location = new Point(349, 15);
			guna2ShadowPanel2.Margin = new Padding(44, 15, 0, 0);
			guna2ShadowPanel2.Name = "guna2ShadowPanel2";
			guna2ShadowPanel2.Radius = 10;
			guna2ShadowPanel2.ShadowColor = Color.LightGray;
			guna2ShadowPanel2.Size = new Size(261, 211);
			guna2ShadowPanel2.TabIndex = 3;
			// 
			// btn_Export
			// 
			btn_Export.BorderRadius = 10;
			btn_Export.CustomizableEdges = customizableEdges3;
			btn_Export.DisabledState.BorderColor = Color.DarkGray;
			btn_Export.DisabledState.CustomBorderColor = Color.DarkGray;
			btn_Export.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
			btn_Export.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
			btn_Export.FillColor = Color.FromArgb(72, 129, 255);
			btn_Export.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btn_Export.ForeColor = Color.White;
			btn_Export.Image = Properties.Resources.subir;
			btn_Export.ImageSize = new Size(50, 50);
			btn_Export.Location = new Point(70, 94);
			btn_Export.Margin = new Padding(20, 3, 3, 3);
			btn_Export.Name = "btn_Export";
			btn_Export.ShadowDecoration.CustomizableEdges = customizableEdges4;
			btn_Export.Size = new Size(122, 85);
			btn_Export.TabIndex = 42;
			btn_Export.Click += btn_Export_Click;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.Location = new Point(27, 42);
			label2.Margin = new Padding(30, 30, 3, 0);
			label2.Name = "label2";
			label2.Size = new Size(182, 24);
			label2.TabIndex = 2;
			label2.Text = "Exportar Archivo";
			// 
			// flowLayoutPanel1
			// 
			flowLayoutPanel1.Controls.Add(title);
			flowLayoutPanel1.Dock = DockStyle.Top;
			flowLayoutPanel1.Location = new Point(0, 0);
			flowLayoutPanel1.Name = "flowLayoutPanel1";
			flowLayoutPanel1.Size = new Size(673, 74);
			flowLayoutPanel1.TabIndex = 22;
			// 
			// title
			// 
			title.AutoSize = true;
			title.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			title.Location = new Point(30, 30);
			title.Margin = new Padding(30, 30, 3, 0);
			title.Name = "title";
			title.Size = new Size(207, 24);
			title.TabIndex = 0;
			title.Text = "Archivo de Clientes";
			// 
			// ClientesAdminUC
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(245, 247, 252);
			Controls.Add(pnl_List);
			Controls.Add(flowLayoutPanel1);
			Margin = new Padding(3, 2, 3, 2);
			Name = "ClientesAdminUC";
			Size = new Size(673, 533);
			pnl_List.ResumeLayout(false);
			guna2ShadowPanel1.ResumeLayout(false);
			guna2ShadowPanel1.PerformLayout();
			guna2ShadowPanel2.ResumeLayout(false);
			guna2ShadowPanel2.PerformLayout();
			flowLayoutPanel1.ResumeLayout(false);
			flowLayoutPanel1.PerformLayout();
			ResumeLayout(false);
		}

        #endregion

        private FlowLayoutPanel pnl_List;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private Guna.UI2.WinForms.Guna2Button btn_Overwrite;
        private Label label1;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel2;
        private Guna.UI2.WinForms.Guna2Button btn_Export;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label title;
    }
}
