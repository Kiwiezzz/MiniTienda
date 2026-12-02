namespace MiniTienda
{
    partial class HomeUC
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
            Guna.Charts.WinForms.ChartFont chartFont1 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.ChartFont chartFont2 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.ChartFont chartFont3 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.ChartFont chartFont4 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Grid grid1 = new Guna.Charts.WinForms.Grid();
            Guna.Charts.WinForms.Tick tick1 = new Guna.Charts.WinForms.Tick();
            Guna.Charts.WinForms.ChartFont chartFont5 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Grid grid2 = new Guna.Charts.WinForms.Grid();
            Guna.Charts.WinForms.Tick tick2 = new Guna.Charts.WinForms.Tick();
            Guna.Charts.WinForms.ChartFont chartFont6 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Grid grid3 = new Guna.Charts.WinForms.Grid();
            Guna.Charts.WinForms.PointLabel pointLabel1 = new Guna.Charts.WinForms.PointLabel();
            Guna.Charts.WinForms.ChartFont chartFont7 = new Guna.Charts.WinForms.ChartFont();
            Guna.Charts.WinForms.Tick tick3 = new Guna.Charts.WinForms.Tick();
            Guna.Charts.WinForms.ChartFont chartFont8 = new Guna.Charts.WinForms.ChartFont();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            flowLayoutPanel3 = new FlowLayoutPanel();
            guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            Chart_Home = new Guna.Charts.WinForms.GunaChart();
            cVentas = new Guna.Charts.WinForms.GunaLineDataset();
            flowLayoutPanel4 = new FlowLayoutPanel();
            pnl_secInfo1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            lbl_Charge = new Label();
            lbl_UserName = new Label();
            guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            guna2ShadowPanel3 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            btnActualizar = new Guna.UI2.WinForms.Guna2Button();
            lblDolar = new Label();
            lblFechaActu = new Label();
            label2 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            title = new Label();
            flowLayoutPanel3.SuspendLayout();
            guna2ShadowPanel1.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            pnl_secInfo1.SuspendLayout();
            guna2ShadowPanel3.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Controls.Add(guna2ShadowPanel1);
            flowLayoutPanel3.Dock = DockStyle.Fill;
            flowLayoutPanel3.Location = new Point(0, 187);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(788, 414);
            flowLayoutPanel3.TabIndex = 21;
            // 
            // guna2ShadowPanel1
            // 
            guna2ShadowPanel1.BackColor = Color.Transparent;
            guna2ShadowPanel1.Controls.Add(Chart_Home);
            guna2ShadowPanel1.FillColor = Color.White;
            guna2ShadowPanel1.Location = new Point(30, 20);
            guna2ShadowPanel1.Margin = new Padding(30, 20, 20, 20);
            guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            guna2ShadowPanel1.Radius = 10;
            guna2ShadowPanel1.ShadowColor = Color.LightGray;
            guna2ShadowPanel1.Size = new Size(744, 380);
            guna2ShadowPanel1.TabIndex = 5;
            // 
            // Chart_Home
            // 
            Chart_Home.Datasets.AddRange(new Guna.Charts.Interfaces.IGunaDataset[] { cVentas });
            chartFont1.FontName = "Arial";
            Chart_Home.Legend.LabelFont = chartFont1;
            Chart_Home.Location = new Point(20, 22);
            Chart_Home.Name = "Chart_Home";
            Chart_Home.Size = new Size(701, 336);
            Chart_Home.TabIndex = 0;
            chartFont2.FontName = "Arial";
            chartFont2.Size = 12;
            chartFont2.Style = Guna.Charts.WinForms.ChartFontStyle.Bold;
            Chart_Home.Title.Font = chartFont2;
            chartFont3.FontName = "Arial";
            Chart_Home.Tooltips.BodyFont = chartFont3;
            chartFont4.FontName = "Arial";
            chartFont4.Size = 9;
            chartFont4.Style = Guna.Charts.WinForms.ChartFontStyle.Bold;
            Chart_Home.Tooltips.TitleFont = chartFont4;
            Chart_Home.XAxes.GridLines = grid1;
            chartFont5.FontName = "Arial";
            tick1.Font = chartFont5;
            Chart_Home.XAxes.Ticks = tick1;
            Chart_Home.YAxes.GridLines = grid2;
            chartFont6.FontName = "Arial";
            tick2.Font = chartFont6;
            Chart_Home.YAxes.Ticks = tick2;
            Chart_Home.ZAxes.GridLines = grid3;
            chartFont7.FontName = "Arial";
            pointLabel1.Font = chartFont7;
            Chart_Home.ZAxes.PointLabels = pointLabel1;
            chartFont8.FontName = "Arial";
            tick3.Font = chartFont8;
            Chart_Home.ZAxes.Ticks = tick3;
            Chart_Home.Load += Chart_Home_Load;
            // 
            // cVentas
            // 
            cVentas.BorderColor = Color.FromArgb(72, 129, 255);
            cVentas.FillColor = Color.FromArgb(72, 129, 255);
            cVentas.Label = "Ventas";
            cVentas.TargetChart = Chart_Home;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.Controls.Add(pnl_secInfo1);
            flowLayoutPanel4.Controls.Add(guna2ShadowPanel3);
            flowLayoutPanel4.Dock = DockStyle.Top;
            flowLayoutPanel4.Location = new Point(0, 60);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(788, 127);
            flowLayoutPanel4.TabIndex = 20;
            // 
            // pnl_secInfo1
            // 
            pnl_secInfo1.BackColor = Color.Transparent;
            pnl_secInfo1.Controls.Add(lbl_Charge);
            pnl_secInfo1.Controls.Add(lbl_UserName);
            pnl_secInfo1.Controls.Add(guna2Panel5);
            pnl_secInfo1.FillColor = Color.White;
            pnl_secInfo1.Location = new Point(30, 3);
            pnl_secInfo1.Margin = new Padding(30, 3, 3, 3);
            pnl_secInfo1.Name = "pnl_secInfo1";
            pnl_secInfo1.Radius = 10;
            pnl_secInfo1.ShadowColor = Color.Gainsboro;
            pnl_secInfo1.ShadowShift = 3;
            pnl_secInfo1.Size = new Size(353, 120);
            pnl_secInfo1.TabIndex = 1;
            // 
            // lbl_Charge
            // 
            lbl_Charge.AutoSize = true;
            lbl_Charge.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Charge.ForeColor = SystemColors.ControlDarkDark;
            lbl_Charge.Location = new Point(120, 47);
            lbl_Charge.Name = "lbl_Charge";
            lbl_Charge.Size = new Size(73, 24);
            lbl_Charge.TabIndex = 2;
            lbl_Charge.Text = "Cargo";
            // 
            // lbl_UserName
            // 
            lbl_UserName.AutoSize = true;
            lbl_UserName.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_UserName.Location = new Point(120, 23);
            lbl_UserName.Name = "lbl_UserName";
            lbl_UserName.Size = new Size(210, 24);
            lbl_UserName.TabIndex = 1;
            lbl_UserName.Text = "Nombre De Usuario";
            // 
            // guna2Panel5
            // 
            guna2Panel5.BackgroundImage = Properties.Resources.avatar;
            guna2Panel5.BackgroundImageLayout = ImageLayout.Zoom;
            guna2Panel5.CustomizableEdges = customizableEdges1;
            guna2Panel5.Location = new Point(20, 13);
            guna2Panel5.Name = "guna2Panel5";
            guna2Panel5.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2Panel5.Size = new Size(94, 95);
            guna2Panel5.TabIndex = 0;
            // 
            // guna2ShadowPanel3
            // 
            guna2ShadowPanel3.BackColor = Color.Transparent;
            guna2ShadowPanel3.Controls.Add(btnActualizar);
            guna2ShadowPanel3.Controls.Add(lblDolar);
            guna2ShadowPanel3.Controls.Add(lblFechaActu);
            guna2ShadowPanel3.Controls.Add(label2);
            guna2ShadowPanel3.FillColor = Color.White;
            guna2ShadowPanel3.Location = new Point(406, 3);
            guna2ShadowPanel3.Margin = new Padding(20, 3, 3, 3);
            guna2ShadowPanel3.Name = "guna2ShadowPanel3";
            guna2ShadowPanel3.Radius = 10;
            guna2ShadowPanel3.ShadowColor = Color.Gainsboro;
            guna2ShadowPanel3.ShadowShift = 3;
            guna2ShadowPanel3.Size = new Size(368, 120);
            guna2ShadowPanel3.TabIndex = 3;
            // 
            // btnActualizar
            // 
            btnActualizar.BorderRadius = 10;
            btnActualizar.CustomizableEdges = customizableEdges3;
            btnActualizar.DisabledState.BorderColor = Color.DarkGray;
            btnActualizar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnActualizar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnActualizar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnActualizar.FillColor = Color.FromArgb(72, 129, 255);
            btnActualizar.Font = new Font("Arial Rounded MT Bold", 12F);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(234, 74);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnActualizar.Size = new Size(111, 34);
            btnActualizar.TabIndex = 18;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += btnActualizar_ClickAsync;
            // 
            // lblDolar
            // 
            lblDolar.AutoSize = true;
            lblDolar.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDolar.Location = new Point(135, 39);
            lblDolar.Name = "lblDolar";
            lblDolar.Size = new Size(86, 32);
            lblDolar.TabIndex = 3;
            lblDolar.Text = "00,00";
            // 
            // lblFechaActu
            // 
            lblFechaActu.AutoSize = true;
            lblFechaActu.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFechaActu.ForeColor = SystemColors.ControlDarkDark;
            lblFechaActu.Location = new Point(20, 83);
            lblFechaActu.Name = "lblFechaActu";
            lblFechaActu.Size = new Size(103, 15);
            lblFechaActu.TabIndex = 4;
            lblFechaActu.Text = "Actualización: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(107, 15);
            label2.Name = "label2";
            label2.Size = new Size(155, 24);
            label2.TabIndex = 3;
            label2.Text = "Tasa del Dolar";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(title);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(788, 60);
            flowLayoutPanel1.TabIndex = 19;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title.Location = new Point(30, 30);
            title.Margin = new Padding(30, 30, 3, 0);
            title.Name = "title";
            title.Size = new Size(67, 24);
            title.TabIndex = 1;
            title.Text = "Inicio";
            // 
            // HomeUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 252);
            Controls.Add(flowLayoutPanel3);
            Controls.Add(flowLayoutPanel4);
            Controls.Add(flowLayoutPanel1);
            Name = "HomeUC";
            Size = new Size(788, 601);
            Load += HomeUC_Load;
            flowLayoutPanel3.ResumeLayout(false);
            guna2ShadowPanel1.ResumeLayout(false);
            flowLayoutPanel4.ResumeLayout(false);
            pnl_secInfo1.ResumeLayout(false);
            pnl_secInfo1.PerformLayout();
            guna2ShadowPanel3.ResumeLayout(false);
            guna2ShadowPanel3.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel3;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private Guna.Charts.WinForms.GunaChart Chart_Home;
        private FlowLayoutPanel flowLayoutPanel4;
        private Guna.UI2.WinForms.Guna2ShadowPanel pnl_secInfo1;
        private Label lbl_Charge;
        private Label lbl_UserName;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label title;
		private Label label2;
		private Label lblDolar;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel3;
        private Guna.UI2.WinForms.Guna2Button btnActualizar;
        private Label lblFechaActu;
        private Guna.Charts.WinForms.GunaLineDataset cVentas;
    }
}
