using MiniTienda.Controllers;
using System;
using System.IO;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class ProductosAdminUC : UserControl
    {
        readonly InventoryManager inventoryManager = InventoryManager.Instance;

        public ProductosAdminUC()
        {
            InitializeComponent();
        }

        private void btn_Export_Click(object? sender, EventArgs e)
        {
            string rutaExe = AppDomain.CurrentDomain.BaseDirectory;
            string archivoProductsCsv = Path.Combine(rutaExe, "Data", "products.csv");

            using SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos CSV (*.csv)|*.csv",
                Title = "Guardar archivo CSV como",
                FileName = "products.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(archivoProductsCsv, saveFileDialog.FileName, overwrite: true);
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
            var result = MessageBox.Show(
                "Esta operación reemplazará todos los datos en su archivo interno products.csv con los nuevos datos importados. ¿Desea continuar?",
                "Advertencia de Sobrescritura",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                MessageBox.Show("La operación fue cancelada.", "Operación Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Archivos CSV (*.csv)|*.csv",
                Title = "Seleccionar archivo CSV"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                bool imported = inventoryManager.ImportProducts(openFileDialog.FileName, true);
                if (imported)
                    MessageBox.Show("Archivo importado y productos sobrescritos correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No se pudo importar el archivo CSV. Verifique el formato.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("La operación fue cancelada.", "Operación Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Archivos CSV (*.csv)|*.csv",
                Title = "Seleccionar archivo CSV"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                bool imported = inventoryManager.ImportProducts(openFileDialog.FileName, false);
                if (imported)
                    MessageBox.Show("Archivo importado y productos agregados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No se pudo importar el archivo CSV. Verifique el formato.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("La operación fue cancelada.", "Operación Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
