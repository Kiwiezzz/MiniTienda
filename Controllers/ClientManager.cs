using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Controllers
{
    internal class ClientManager
    {
        private static ClientManager? instance = null;
        private List<Client> clients;

        public event Action? OnClientsUpdate;

        readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "clients.csv");
        readonly string filePathAux = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "clients.tmp.csv");

        private ClientManager()
        {
            clients = new List<Client>();

            string? dataDir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dataDir) && !Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            if (File.Exists(filePath))
            {
                LoadClientsFromCsv();
            }
            else
            {
                File.WriteAllText(filePath, string.Empty);
            }
        }

        public static ClientManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ClientManager();
                }
                return instance;
            }
        }

        private void SaveClientsToCsv()
        {
            string? dataDir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dataDir) && !Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            using (StreamWriter writer = new StreamWriter(filePathAux, append: false))
            {
                foreach (var client in clients)
                {
                    string csvLine = $"{client.Id},{CsvHelper.Escape(client.Name)},{CsvHelper.Escape(client.Rif)},{CsvHelper.Escape(client.Address)},{CsvHelper.Escape(client.Phone)},{client.Status}";
                    writer.WriteLine(csvLine);
                }
            }
            File.Move(filePathAux, filePath, overwrite: true);
            OnClientsUpdate?.Invoke();
        }

        internal static List<Client>? ParseClientsFile(string path, bool requireAtLeastOneRow = false)
        {
            var parsed = new List<Client>();
            bool firstNonEmptyLine = true;

            using var reader = new StreamReader(path);
            while (!reader.EndOfStream)
            {
                string? line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = CsvHelper.ParseLine(line);
                if (firstNonEmptyLine)
                {
                    firstNonEmptyLine = false;
                    // Omitir cabecera opcional si el primer campo no es entero
                    if (values.Length == 6 && !int.TryParse(values[0].Trim(), out _) &&
                        values[0].Trim().Equals("id", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                if (values.Length != 6 || !int.TryParse(values[0].Trim(), out int id))
                {
                    throw new FormatException($"Formato de fila inválido: '{line}'. Se esperaban 6 columnas separadas por coma.");
                }

                string name = values[1].Trim();
                string rif = values[2].Trim();
                string address = values[3].Trim();
                string phone = values[4].Trim();
                string statusStg = values[5].Trim();

                ClientStatus status = ClientStatus.Deleted;
                if (statusStg.Equals("Deteled", StringComparison.OrdinalIgnoreCase))
                {
                    status = ClientStatus.Deleted;
                }
                else if (Enum.TryParse<ClientStatus>(statusStg, ignoreCase: true, out ClientStatus statusEnum))
                {
                    status = statusEnum;
                }

                parsed.Add(new Client(id, name, rif, address, phone, status));
            }

            if (requireAtLeastOneRow && parsed.Count == 0)
                return null;

            return parsed;
        }

        internal void LoadClientsFromCsv()
        {
            try
            {
                var loaded = ParseClientsFile(filePath, requireAtLeastOneRow: false);
                if (loaded != null)
                {
                    clients = loaded;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar Clientes desde el archivo CSV: " + ex.Message);
            }
        }

        public int GetNextAvailableId()
        {
            int nextId = 1;
            while (clients.Any(c => c.Id == nextId))
            {
                nextId++;
            }
            return nextId;
        }

        public bool ExistsRif(string rif, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(rif)) return false;
            string normalized = rif.Trim().ToUpperInvariant();
            return clients.Any(c =>
                c.Status == ClientStatus.Available &&
                (!excludeId.HasValue || c.Id != excludeId.Value) &&
                string.Equals(c.Rif.Trim(), normalized, StringComparison.OrdinalIgnoreCase));
        }

        public void AddClient(Client client)
        {
            clients.Add(client);
            SaveClientsToCsv();
        }

        public void UpdateClient(Client updatedClient)
        {
            Client? existing = clients.FirstOrDefault(c => c.Id == updatedClient.Id);
            if (existing != null)
            {
                existing.Name = updatedClient.Name;
                existing.Rif = updatedClient.Rif;
                existing.Address = updatedClient.Address;
                existing.Phone = updatedClient.Phone;
                existing.Status = updatedClient.Status;
                SaveClientsToCsv();
            }
        }

        public void RemoveClient(Client _client)
        {
            if (_client != null)
            {
                Client? client = clients.FirstOrDefault(p => p.Id == _client.Id);
                if (client != null)
                {
                    client.Status = ClientStatus.Deleted;
                    SaveClientsToCsv();
                }
            }
        }

        public List<Client> GetAvailableClients()
        {
            return clients.Where(c => c.Status == ClientStatus.Available).ToList();
        }

        public List<Client> getClientsById(int page)
        {
            int safePage = Math.Max(1, page);
            return clients
                .Where(p => p.Status == ClientStatus.Available)
                .OrderBy(p => p.Id)
                .Skip((safePage - 1) * 10)
                .Take(10)
                .ToList();
        }

        public List<Client> getClientByFilter(string _filter)
        {
            string normalizedFilter = RemoveDiacritics(_filter.ToLowerInvariant());

            return clients.Where(p =>
                p.Status == ClientStatus.Available && (
                RemoveDiacritics(p.Name.ToLowerInvariant()).Contains(normalizedFilter) ||
                p.Rif.ToLowerInvariant().Contains(normalizedFilter) ||
                p.Phone.Contains(normalizedFilter))
            ).ToList();
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            return string.Concat(
                text.Normalize(NormalizationForm.FormD)
                    .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            ).Normalize(NormalizationForm.FormC);
        }

        public List<Client> GetClients()
        {
            return clients;
        }

        public Client? GetClientById(int id)
        {
            return clients.FirstOrDefault(p => p.Id == id);
        }

        public void ImportClients()
        {
            var result = MessageBox.Show(
                "Esta operación reemplazará todos los datos en su archivo interno clients.csv con los nuevos datos importados. ¿Desea continuar?",
                "Advertencia de Sobrescritura",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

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

            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("La operación fue cancelada.", "Operación Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var importedClients = ParseClientsFile(openFileDialog.FileName, requireAtLeastOneRow: true);
                if (importedClients == null || importedClients.Count == 0)
                {
                    MessageBox.Show("El archivo CSV seleccionado está vacío o no contiene registros válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clients = importedClients;
                SaveClientsToCsv();
                MessageBox.Show("Archivo importado y datos sobrescritos correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al importar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
