using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class FacturaAdminUC : UserControl
    {
        readonly string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Facturas");
        DataTable pdfTable = new DataTable();

        public FacturaAdminUC()
        {
            InitializeComponent();
            DataGridView_Facturas.CellClick += DataGridView_Facturas_CellClick;
            LoadPDFs(folderPath);
        }

        private void DataGridView_Facturas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            var colVer = DataGridView_Facturas.Columns["Ver"];
            if (colVer == null || e.RowIndex < 0 || e.ColumnIndex != colVer.Index)
                return;

            string? filePath = DataGridView_Facturas.Rows[e.RowIndex].Cells["Ruta"]?.Value?.ToString();
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo abrir la factura: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("El archivo de factura no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPDFs(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var pdfFiles = Directory.GetFiles(path, "Factura_*.pdf");

            pdfTable = new DataTable();
            pdfTable.Columns.Add("Nombre de la Factura", typeof(string));
            pdfTable.Columns.Add("Ruta", typeof(string));

            foreach (var file in pdfFiles)
            {
                pdfTable.Rows.Add(Path.GetFileName(file), file);
            }

            DataGridView_Facturas.DataSource = pdfTable;

            if (DataGridView_Facturas.Columns["Ver"] == null)
            {
                DataGridViewImageColumn img_See = new DataGridViewImageColumn
                {
                    Name = "Ver",
                    HeaderText = "",
                    Image = Properties.Resources.Show,
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    Width = 50
                };
                DataGridView_Facturas.Columns.Add(img_See);
            }

            var colRuta = DataGridView_Facturas.Columns["Ruta"];
            if (colRuta != null)
            {
                colRuta.Visible = false;
            }
        }

        private void DataGridView_Facturas_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
        }

        private void btn_Refresh_Click(object? sender, EventArgs e)
        {
            LoadPDFs(folderPath);
        }

        private void guna2TextBox2_TextChanged(object? sender, EventArgs e)
        {
            string filterText = guna2TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                pdfTable.DefaultView.RowFilter = string.Empty;
                DataGridView_Facturas.DataSource = pdfTable;
            }
            else
            {
                DataView filteredView = pdfTable.DefaultView;
                string escapedFilter = EscapeLikeValue(filterText);
                filteredView.RowFilter = $"[Nombre de la Factura] LIKE '%{escapedFilter}%'";
                DataGridView_Facturas.DataSource = filteredView;
            }
        }

        private static string EscapeLikeValue(string value)
        {
            StringBuilder sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                switch (c)
                {
                    case '[':
                    case ']':
                    case '*':
                    case '%':
                        sb.Append('[').Append(c).Append(']');
                        break;
                    case '\'':
                        sb.Append("''");
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
