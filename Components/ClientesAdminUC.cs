using MiniTienda.Controllers;
using System;
using System.IO;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class ClientesAdminUC : UserControl
    {
        readonly ClientManager clientManager = ClientManager.Instance;

        public ClientesAdminUC()
        {
            InitializeComponent();
        }

        private void btn_Export_Click(object? sender, EventArgs e)
        {
            string rutaExe = AppDomain.CurrentDomain.BaseDirectory;
            string archivoClientsCsv = Path.Combine(rutaExe, "Data", "clients.csv");

            using SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos CSV (*.csv)|*.csv",
                Title = "Guardar archivo CSV como",
                FileName = "clients.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(archivoClientsCsv, saveFileDialog.FileName, overwrite: true);
                    MessageBox.Show("Archivo exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Overwrite_Click(object? sender, EventArgs e)
        {
            clientManager.ImportClients();
        }
    }
}
