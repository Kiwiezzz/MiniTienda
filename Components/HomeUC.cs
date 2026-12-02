using MiniTienda.Controllers;
using MiniTienda.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniTienda
{
    public partial class HomeUC : UserControl
    {
        readonly SessionState session = SessionState.Instance;
        readonly TasaCambio tasa = TasaCambio.Instancia;
        readonly CartManager cartManager = CartManager.Instance;
        bool _isUpdatingRate;

        public HomeUC()
        {
            InitializeComponent();
            CargarGrafico();
            cartManager.OnSaleCompleted += RefrescarGrafico;
            session.OnUsersChanged += RefreshUserHeader;
            Disposed += (_, _) =>
            {
                cartManager.OnSaleCompleted -= RefrescarGrafico;
                session.OnUsersChanged -= RefreshUserHeader;
            };

            RefreshUserHeader();

            lblDolar.Cursor = Cursors.Hand;
            lblDolar.Click += lblDolar_Click;
        }

        private void RefreshUserHeader()
        {
            if (IsDisposed || Disposing) return;
            lbl_UserName.Text = session.CurrentUser?.Name ?? string.Empty;
            lbl_Charge.Text = (session.CurrentUser != null && session.CurrentUser.Role == UserRole.user)
                ? "Usuario"
                : "Administrador";
        }

        private void MostrarTasaActual()
        {
            if (IsDisposed || Disposing) return;
            lblDolar.Text = tasa.GetTasa().ToString("F2");
            DateTime fecha = tasa.GetFechaActualizacion();
            lblFechaActu.Text = fecha == DateTime.MinValue
                ? "Actualizado: Sin registro"
                : "Actualizado: " + fecha.ToString("yyyy-MM-dd HH:mm");
        }

        private void HomeUC_Load(object? sender, EventArgs e)
        {
            MostrarTasaActual();
        }

        private async void btnActualizar_ClickAsync(object? sender, EventArgs e)
        {
            if (_isUpdatingRate) return;
            await ActualizarTasaMostrar();
            if (!IsDisposed && !Disposing)
            {
                RefrescarGrafico();
            }
        }

        private async Task ActualizarTasaMostrar()
        {
            _isUpdatingRate = true;
            btnActualizar.Enabled = false;
            try
            {
                bool actualizado = await tasa.ActualizarTasaDesdeAPIAsync();
                if (IsDisposed || Disposing) return;

                if (actualizado)
                {
                    MostrarTasaActual();
                }
                else
                {
                    var resp = MessageBox.Show(
                        "No se pudo actualizar la tasa automáticamente desde internet.\n¿Desea ingresar la tasa manualmente?",
                        "Tasa de Cambio",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (resp == DialogResult.Yes)
                    {
                        SolicitarTasaManual();
                    }
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    MessageBox.Show($"Error al actualizar la tasa: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _isUpdatingRate = false;
                if (!IsDisposed && !Disposing)
                {
                    btnActualizar.Enabled = true;
                }
            }
        }

        private void lblDolar_Click(object? sender, EventArgs e)
        {
            if (session.CurrentUser?.Role == UserRole.admin)
            {
                SolicitarTasaManual();
            }
        }

        private void SolicitarTasaManual()
        {
            using Form prompt = new Form
            {
                Width = 340,
                Height = 170,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Establecer Tasa Manual (Bs/USD)",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label { Left = 18, Top = 18, Width = 290, Text = "Ingrese la tasa Bs. por 1 USD:" };
            TextBox inputBox = new TextBox { Left = 18, Top = 45, Width = 285, Text = tasa.GetTasa() > 0 ? tasa.GetTasa().ToString("0.##", CultureInfo.InvariantCulture) : "" };
            Button confirmation = new Button { Text = "Guardar", Left = 135, Width = 80, Top = 85, DialogResult = DialogResult.OK };
            Button cancel = new Button { Text = "Cancelar", Left = 223, Width = 80, Top = 85, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            if (prompt.ShowDialog(this) == DialogResult.OK)
            {
                string raw = inputBox.Text.Trim().Replace(',', '.');
                if (float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float nuevaTasa) && nuevaTasa > 0f)
                {
                    tasa.EstablecerTasaManual(nuevaTasa);
                    MostrarTasaActual();
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numérico mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Chart_Home_Load(object? sender, EventArgs e)
        {
        }

        private void RefrescarGrafico()
        {
            if (IsDisposed || Disposing) return;

            cVentas.DataPoints.Clear();
            CargarGrafico();
            Chart_Home.Update();
        }

        private void CargarGrafico()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "totales.csv");
            string legacyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "totales.csv");
            string pathToRead = File.Exists(filePath) ? filePath : legacyPath;

            if (!File.Exists(pathToRead))
            {
                string? dataDir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dataDir) && !Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }
                File.WriteAllText(filePath, string.Empty);
                return;
            }

            try
            {
                List<double> totales = new List<double>();
                string[] lineas = File.ReadAllLines(pathToRead);

                foreach (var linea in lineas)
                {
                    if (double.TryParse(linea, NumberStyles.Float, CultureInfo.InvariantCulture, out double total) ||
                        double.TryParse(linea, out total))
                    {
                        totales.Add(total);
                    }
                }

                int i = 1;
                foreach (var venta in totales)
                {
                    cVentas.DataPoints.Add(i.ToString(), venta);
                    i++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el gráfico: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
