using MiniTienda.Controllers;
using MiniTienda.Enums;
using MiniTienda.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MiniTienda.Views.Modals
{
    public partial class Facturar : Form
    {
        sealed class InvoiceLineItem
        {
            [DisplayName("Código")]
            public int Id { get; init; }

            [DisplayName("Descripción")]
            public string Name { get; init; } = string.Empty;

            [DisplayName("Cantidad")]
            public int Stock { get; init; }

            [DisplayName("Precio Unit.")]
            public float Price { get; init; }

            [DisplayName("Importe")]
            public float Importe { get; init; }
        }

        readonly CartManager cartManager = CartManager.Instance;
        readonly CompanyManager companyManager = CompanyManager.Instance;

        private static readonly string counterPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "factura_counter.txt");
        private int facturaNumero;
        private readonly PrintDocument printDocument;
        private int currentRow = 0;
        private readonly Image logo;

        public Facturar()
        {
            InitializeComponent();
            facturaNumero = ObtenerSiguienteNumeroFactura();
            lbl_Date.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            lbl_Logo2.Text = companyManager.GetCompany().Name;

            printDocument = new PrintDocument();
            printDocument.PrintPage += printDocument_PrintPage;
            logo = Properties.Resources.EmpresaLogo;

            UpdateFields();

            CartManager.Instance.OnClientIdChange += UpdateFields;
            FormClosed += (_, _) =>
            {
                CartManager.Instance.OnClientIdChange -= UpdateFields;
                printDocument.PrintPage -= printDocument_PrintPage;
                printDocument.Dispose();
            };
        }

        private static int ObtenerSiguienteNumeroFactura()
        {
            if (File.Exists(counterPath) && int.TryParse(File.ReadAllText(counterPath).Trim(), out int lastNumber) && lastNumber >= 0)
            {
                return lastNumber + 1;
            }
            return 1;
        }

        private static void GuardarNumeroFactura(int numero)
        {
            string? dir = Path.GetDirectoryName(counterPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllText(counterPath, numero.ToString(CultureInfo.InvariantCulture));
        }

        private Client? GetSelectedValidClient()
        {
            if (cartManager.ClientId <= 0) return null;
            var client = ClientManager.Instance.GetClientById(cartManager.ClientId);
            return client != null && client.Status == ClientStatus.Available ? client : null;
        }

        private string FormatMoney(decimal amount)
        {
            return $"{cartManager.CurrencySymbol} {amount:N2}";
        }

        void UpdateFields()
        {
            if (IsDisposed || Disposing) return;

            cartManager.RecalculateTotals();
            string sym = cartManager.CurrencySymbol;
            float rate = cartManager.ActiveRate;

            txtSubtotal.Text = $"{sym} {cartManager.Subtotal:F2}";
            txtIVA.Text = $"{sym} {cartManager.Iva:F2}";
            if (cartManager.InBolivares)
            {
                label6.Text = cartManager.ApplyTaxRetention ? "RET. IVA:" : "IGTF:";
                txtRetenciones.Text = cartManager.ApplyTaxRetention
                    ? $"-{sym} {cartManager.RetencionIva:F2}"
                    : $"{sym} 0.00";
            }
            else
            {
                label6.Text = "IGTF:";
                txtRetenciones.Text = $"{sym} {cartManager.Igtf:F2}";
            }
            txtTotal.Text = $"{sym} {cartManager.Total:F2}";

            var lines = cartManager.GetProducts()
                .Select(p =>
                {
                    float unitPrice = (float)Math.Round(p.Price * rate, 2);
                    float lineTotal = (float)Math.Round(unitPrice * p.Stock, 2);
                    return new InvoiceLineItem
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Stock = p.Stock,
                        Price = unitPrice,
                        Importe = lineTotal
                    };
                })
                .ToList();

            DataGridView_Sell.DataSource = new BindingList<InvoiceLineItem>(lines);

            var client = GetSelectedValidClient();
            if (client != null)
            {
                txtCliente.Text = client.Name;
                lbl_Address.Text = client.Address;
                lbl_Rif.Text = client.Rif;
            }
            else
            {
                txtCliente.Text = string.Empty;
                lbl_Address.Text = "-";
                lbl_Rif.Text = "-";
            }
        }

        private void btn_Save_Click(object? sender, EventArgs e)
        {
            using var clientesModal = new ClientesDataGrid();
            clientesModal.ShowDialog(this);
        }

        private bool PDFClick()
        {
            var client = GetSelectedValidClient();
            if (client == null)
            {
                MessageBox.Show("Debe seleccionar un cliente válido para continuar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (DataGridView_Sell.Rows.Count == 0)
            {
                MessageBox.Show("El carrito no contiene productos para facturar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            const string pdfPrinterName = "Microsoft Print to PDF";
            bool printerInstalled = PrinterSettings.InstalledPrinters
                .Cast<string>()
                .Any(p => string.Equals(p, pdfPrinterName, StringComparison.OrdinalIgnoreCase));

            if (!printerInstalled)
            {
                MessageBox.Show($"La impresora '{pdfPrinterName}' no está instalada o habilitada en Windows.", "Error de impresión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string facturasDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Facturas");
            if (!Directory.Exists(facturasDir))
                Directory.CreateDirectory(facturasDir);

            string outputPath = Path.Combine(facturasDir, $"Factura_{facturaNumero:D4}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            printDocument.PrinterSettings.PrintToFile = true;
            printDocument.PrinterSettings.PrinterName = pdfPrinterName;
            printDocument.PrinterSettings.PrintFileName = outputPath;

            try
            {
                currentRow = 0;
                printDocument.Print();
                GuardarNumeroFactura(facturaNumero);
                facturaNumero++;

                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = outputPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Factura generada, pero no se pudo abrir automáticamente: {ex.Message}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar la factura: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void printDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;

            float yPosition = e.MarginBounds.Top;
            float pageWidth = e.MarginBounds.Width;

            using Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            using Font subHeaderFont = new Font("Arial", 10, FontStyle.Bold);
            using Font font = new Font("Arial", 9.5f);
            using StringFormat cellFormat = new StringFormat(StringFormatFlags.NoWrap)
            {
                Trimming = StringTrimming.EllipsisCharacter,
                LineAlignment = StringAlignment.Center
            };

            var company = companyManager.GetCompany();
            var client = GetSelectedValidClient();

            if (currentRow == 0)
            {
                if (logo != null)
                {
                    float logoWidth = 80;
                    float logoHeight = 80;
                    float logoX = (pageWidth - logoWidth) / 2 + e.MarginBounds.Left;
                    e.Graphics.DrawImage(logo, logoX, yPosition, logoWidth, logoHeight);
                    yPosition += logoHeight + 12;
                }

                e.Graphics.DrawString(company.Name, headerFont, Brushes.Black, e.MarginBounds.Left, yPosition);
                yPosition += 26;
                e.Graphics.DrawString($"RIF Empresa: {company.Rif}  |  Dirección: {company.Address}", font, Brushes.Black, e.MarginBounds.Left, yPosition);
                yPosition += 20;
                e.Graphics.DrawString($"Factura N°: {facturaNumero:D4}    Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", subHeaderFont, Brushes.Black, e.MarginBounds.Left, yPosition);
                yPosition += 22;

                if (client != null)
                {
                    e.Graphics.DrawString($"Cliente: {client.Name}   |   Cédula/RIF: {client.Rif}", font, Brushes.Black, e.MarginBounds.Left, yPosition);
                    yPosition += 18;
                    e.Graphics.DrawString($"Dirección Cliente: {client.Address}   |   Tel: {client.Phone}", font, Brushes.Black, e.MarginBounds.Left, yPosition);
                    yPosition += 24;
                }
            }

            string[] headers = { "Cant.", "Descripción", "Precio Unit.", "Importe" };
            float[] columnWidths = { 70, pageWidth - 310, 120, 120 };
            float xPos = e.MarginBounds.Left;

            for (int i = 0; i < headers.Length; i++)
            {
                var headerRect = new RectangleF(xPos, yPosition, columnWidths[i], 22);
                e.Graphics.DrawRectangle(Pens.Black, xPos, yPosition, columnWidths[i], 22);
                e.Graphics.DrawString(headers[i], subHeaderFont, Brushes.Black, RectangleF.Inflate(headerRect, -4, 0), cellFormat);
                xPos += columnWidths[i];
            }
            yPosition += 22;

            const float totalsBlockHeight = 135f;

            while (currentRow < DataGridView_Sell.Rows.Count)
            {
                if (yPosition + 22 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataGridViewRow row = DataGridView_Sell.Rows[currentRow];
                if (row.DataBoundItem is InvoiceLineItem item)
                {
                    xPos = e.MarginBounds.Left;
                    string[] rowValues =
                    {
                        item.Stock.ToString(CultureInfo.InvariantCulture),
                        item.Name,
                        FormatMoney((decimal)item.Price),
                        FormatMoney((decimal)item.Importe)
                    };

                    for (int col = 0; col < rowValues.Length; col++)
                    {
                        var cellRect = new RectangleF(xPos, yPosition, columnWidths[col], 22);
                        e.Graphics.DrawRectangle(Pens.Black, xPos, yPosition, columnWidths[col], 22);
                        e.Graphics.DrawString(rowValues[col], font, Brushes.Black, RectangleF.Inflate(cellRect, -4, 0), cellFormat);
                        xPos += columnWidths[col];
                    }
                    yPosition += 22;
                }

                currentRow++;
            }

            if (yPosition + totalsBlockHeight > e.MarginBounds.Bottom)
            {
                e.HasMorePages = true;
                return;
            }

            yPosition += 16;
            var summaryLines = new List<(string Label, string Value)>
            {
                ("Subtotal:", txtSubtotal.Text),
                ("IVA (16%):", txtIVA.Text)
            };

            if (cartManager.ApplyTaxRetention && cartManager.RetencionIva > 0f)
            {
                summaryLines.Add(("Retención IVA (75%):", $"-{cartManager.CurrencySymbol} {cartManager.RetencionIva:F2}"));
            }

            if (!cartManager.InBolivares)
            {
                summaryLines.Add(("IGTF (3%):", $"{cartManager.CurrencySymbol} {cartManager.Igtf:F2}"));
            }

            summaryLines.Add(("TOTAL:", txtTotal.Text));

            foreach (var (lbl, val) in summaryLines)
            {
                Font lineFont = lbl == "TOTAL:" ? subHeaderFont : font;
                e.Graphics.DrawString(lbl, lineFont, Brushes.Black, e.MarginBounds.Left, yPosition);
                e.Graphics.DrawString(val, lineFont, Brushes.Black, e.MarginBounds.Left + 180, yPosition);
                yPosition += 20;
            }

            if (!string.IsNullOrWhiteSpace(txtNotas.Text))
            {
                yPosition += 8;
                var noteRect = new RectangleF(e.MarginBounds.Left, yPosition, pageWidth, 40);
                e.Graphics.DrawString($"Nota: {txtNotas.Text.Trim()}", font, Brushes.Black, noteRect);
            }

            e.HasMorePages = false;
        }

        private void btn_Finalizar_Click(object? sender, EventArgs e)
        {
            if (GetSelectedValidClient() == null)
            {
                MessageBox.Show("Debe seleccionar un cliente válido para continuar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!cartManager.ValidateCartStock(out string stockError))
            {
                MessageBox.Show(stockError, "Inventario insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!PDFClick())
            {
                return;
            }

            decimal totalVentaUsd = (decimal)cartManager.TotalUsd;
            bool success = cartManager.Finalizar();
            if (success)
            {
                GuardarTotalEnCSV(totalVentaUsd);
                cartManager.NotifySaleCompleted();
                MessageBox.Show("Venta realizada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                MessageBox.Show("No se pudo finalizar la venta porque el inventario cambió o el carrito está vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GuardarTotalEnCSV(decimal totalUsd)
        {
            try
            {
                string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }

                string csvFilePath = Path.Combine(dataDir, "totales.csv");
                string legacyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "totales.csv");

                // Migrar historial legacy antes de agregar la primera venta en Data\totales.csv
                if (!File.Exists(csvFilePath) && File.Exists(legacyPath))
                {
                    File.Copy(legacyPath, csvFilePath, overwrite: false);
                }

                using StreamWriter writer = new StreamWriter(csvFilePath, append: true);
                writer.WriteLine(totalUsd.ToString("F2", CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el total en el archivo CSV: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
