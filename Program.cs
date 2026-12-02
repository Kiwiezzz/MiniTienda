using MiniTienda.Views;

namespace MiniTienda
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            CreateDirectories();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
        private static void CreateDirectories()
        {
            string rootPath = AppDomain.CurrentDomain.BaseDirectory;
            string dataDirectoryPath = Path.Combine(rootPath, "Data");
            string billDirectoryPath = Path.Combine(rootPath, "Facturas");

            if (!Directory.Exists(dataDirectoryPath))
            {
                // Si no existe, crea el directorio "Data"
                Directory.CreateDirectory(dataDirectoryPath);
                string fileProductsPath = Path.Combine(dataDirectoryPath, "products.csv");
                string fileClientsPath = Path.Combine(dataDirectoryPath, "clients.csv");
                File.WriteAllText(fileProductsPath, string.Empty);
                File.WriteAllText(fileClientsPath, string.Empty);
            }

            if (!Directory.Exists(billDirectoryPath))
            {
                // Si no existe, crea el directorio "Data"
                Directory.CreateDirectory(billDirectoryPath);
            }
        }
    }
}