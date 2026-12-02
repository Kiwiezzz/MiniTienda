using MiniTienda.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Controllers
{
    internal class CompanyManager
    {
        private static CompanyManager? instance = null;
        private Company company = new Company("SinNombre", "JXXXXXXX", "SinDireccion");
        private readonly string archivoJson = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "company.json");
        private readonly string legacyArchivoJson = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "company.json");

        public event Action? OnCompanyChanged;

        private CompanyManager()
        {
            loadData();
        }

        public static CompanyManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new CompanyManager();
                }
                return instance;
            }
        }

        void loadData()
        {
            string pathToRead = File.Exists(archivoJson) ? archivoJson : (File.Exists(legacyArchivoJson) ? legacyArchivoJson : string.Empty);

            if (!string.IsNullOrEmpty(pathToRead) && new FileInfo(pathToRead).Length > 0)
            {
                try
                {
                    string jsonString = File.ReadAllText(pathToRead);
                    var datos = JsonSerializer.Deserialize<Company>(jsonString);
                    if (datos != null)
                    {
                        company = new Company(datos.Name, datos.Rif, datos.Address);
                        return;
                    }
                }
                catch
                {
                    // Si el archivo está corrupto, se mantiene el valor por defecto
                }
            }

            company = new Company("SinNombre", "JXXXXXXX", "SinDireccion");
        }

        void EditData(Company _company)
        {
            string? dir = Path.GetDirectoryName(archivoJson);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Serializar el objeto Company a formato JSON
            string jsonString = JsonSerializer.Serialize(_company, new JsonSerializerOptions { WriteIndented = true });

            // Guardar el JSON en el archivo
            File.WriteAllText(archivoJson, jsonString);
        }

        public void EditCompany(Company _company)
        {
            company = _company;
            EditData(_company);
            OnCompanyChanged?.Invoke();
        }

        public Company GetCompany()
        {
            return company;
        }
    }
}
