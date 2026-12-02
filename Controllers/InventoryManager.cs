using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MiniTienda.Controllers
{
    internal partial class InventoryManager
    {
        // :)
        private static InventoryManager? instance = null;
        private List<Product> products;

        public event Action? OnProductsUpdate;

        //Rutas Archivos
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "products.csv");
        string filePathAux = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "products.tmp.csv");

        private InventoryManager()
        {
            products = new List<Product>();

            string? dataDir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dataDir) && !Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            // Cargar datos iniciales del inventario si es necesario (desde archivo o BD)
            if (File.Exists(filePath))
            {
                LoadProductsFromCsv();
            }
            else
            {
                File.WriteAllText(filePath, string.Empty);
            }

        }

        public static InventoryManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InventoryManager();
                }
                return instance;
            }
        }

        /// <summary>
        /// Guarda en un archivo auxiliar.csv toda la lista y borra el anterior productos.csv
        /// funciona para cualquier cambio realizado a la instancia del inventario.
        /// </summary>
        internal void SaveProductsToCsv()
        {
            OrdenarPorId();
            string? dataDir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dataDir) && !Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            using (StreamWriter writer = new StreamWriter(filePathAux, append: false))
            {
                foreach (var p in products)
                {
                    string csvLine = $"{p.Id},{CsvHelper.Escape(p.Name)},{p.Stock},{CsvHelper.Escape(p.Type)},{p.Status},{p.Price.ToString(CultureInfo.InvariantCulture)},{p.Exempt}";
                    writer.WriteLine(csvLine);
                }
            }
            File.Move(filePathAux, filePath, overwrite: true);
            OnProductsUpdate?.Invoke();
        }
        /// <summary>
        /// Lee los productos de un csv y los pasa a una lista de productos.
        /// </summary>
        public void LoadProductsFromCsv()
        {
            try
            {
                products.Clear();
                using (var reader = new StreamReader(filePath))
                {
                    // Lee línea por línea
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var values = CsvHelper.ParseLine(line);

                        if (values.Length == 7)
                        {
                            int id = int.Parse(values[0]);
                            string name = values[1];
                            int stock = int.Parse(values[2]);
                            string type = values[3];
                            string statusStg = values[4];
                            ProductStatus status = ProductStatus.Deleted;
                            if (Enum.TryParse<ProductStatus>(statusStg, out ProductStatus statusEnum))
                            {
                                status = statusEnum;
                            }
                            float price = float.Parse(values[5], CultureInfo.InvariantCulture);
                            bool exempt = bool.Parse(values[6]);

                            Product product = new Product(id, name, stock, type, status, price, exempt);
                            products.Add(product);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos desde el archivo CSV: " + ex.Message);
            }
        }

        /// <summary>
        /// Agrega productos al csv
        /// </summary>
        /// <param name="product">Producto a agregar</param>
        public void AddProduct(Product product)
        {
            products.Add(product);

            SaveProductsToCsv();
        }

        public void UpdateProduct(Product updatedProduct)
        {
            Product? existing = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (existing != null)
            {
                existing.Name = updatedProduct.Name;
                existing.Stock = updatedProduct.Stock;
                existing.Type = updatedProduct.Type;
                existing.Price = updatedProduct.Price;
                existing.Exempt = updatedProduct.Exempt;
                existing.Status = updatedProduct.Status;
                SaveProductsToCsv();
            }
        }

        /// <summary>
        /// Elimina un producto pero no completamente
        /// </summary>
        /// <param name="_product">Producto a eliminar</param>
        public void RemoveProduct(Product product)
        {
            if (product != null)
            {
                Product? coincidence = products.FirstOrDefault(p => p.Id == product.Id);
                if (coincidence != null)
                {
                    coincidence.Status = ProductStatus.Deleted;
                    SaveProductsToCsv();
                }
            }
        }

        public void RemoveProductsCsv(Product product)
        {
            if (product != null)
            {
                products.Remove(product);
                SaveProductsToCsv();
            }
        }

        public List<Product> GetAvailableProducts()
        {
            return products.Where(p => p.Status == ProductStatus.Available).ToList();
        }

        public List<Product> getProductsById(int page)
        {
            int pagesize = 8;
            int safePage = Math.Max(1, page);
            var filteredProducts = products
                                  .Where(p => p.Status == ProductStatus.Available)
                                  .OrderBy(p => p.Id)            // Ordenar los productos por ID
                                  .Skip((safePage - 1) * pagesize)         // Saltar los elementos de las páginas anteriores
                                  .Take(pagesize)                      // Tomar el número de elementos de la página actual
                                  .ToList();

            return filteredProducts;
        }

        public List<Product> getProductByFilter(string _filter)
        {
            string normalizedFilter = RemoveDiacritics(_filter.ToLower());

            // Aplicar filtros según el criterio solo sobre productos disponibles
            var filteredProducts = products.Where(p =>
                p.Status == ProductStatus.Available && (
                // Filtrar por nombre si el filtro no es una palabra clave especial
                RemoveDiacritics(p.Name.ToLower()).Contains(normalizedFilter) ||
                // Filtro por palabras clave
                (normalizedFilter == "optimo" && p.Stock >= 20) ||
                (normalizedFilter == "limitado" && p.Stock > 0 && p.Stock < 20) ||
                (normalizedFilter == "agotado" && p.Stock == 0))
            ).ToList();


            return filteredProducts;
        }

        // Método para eliminar acentos
        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            // Normaliza y elimina los diacríticos
            return string.Concat(
                text.Normalize(NormalizationForm.FormD)
                    .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            ).Normalize(NormalizationForm.FormC); // Reconstruir cadena sin diacríticos
        }

        public void ResStock(Product product, ref int amount)
        {

            product.Stock -= amount;
            SaveProductsToCsv();
        }

        public void ResProductOnCheckOut()
        {

            //foreach (Product product in products)
            //{
            //    MessageBox.Show((product.Stock).ToString());
            //}
            //foreach (Product cartProduct in CartManager.Instance.GetProducts())
            //{
            //    Product inventoryProduct = this.GetProducts().First(p => p.Id == cartProduct.Id);

            //    if (inventoryProduct != null && inventoryProduct.Stock >= cartProduct.Stock)
            //    {
            //        // Resta la cantidad del producto en el carrito del inventario
            //        MessageBox.Show((inventoryProduct.Stock).ToString());
            //        MessageBox.Show((cartProduct.Stock).ToString());
            //        MessageBox.Show((inventoryProduct.Stock - cartProduct.Stock).ToString());
            //    }
            //    else
            //    {
            //        MessageBox.Show($"El producto {cartProduct.Name} no tiene suficiente stock en el inventario o no existe.");
            //    }
            //}
        }

        /// <summary>
        /// Obtiene la lista de productos
        /// </summary>
        /// <returns>Lista de Productos</returns>
        public List<Product> GetProducts()
        {
            return products;
        }

        public Product? GetProductById(int id)
        {
            try
            {
                Product? product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    if (product.Status == ProductStatus.Deleted)
                    {
                        throw new Exception("Producto no disponible");
                    }
                    else
                    {
                        return product;
                    }
                }
                else
                {
                    throw new Exception("Producto no Encontrado");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Otros métodos para actualizar y consultar

        /// <summary>
        /// Ordena la lista de productos en el inventario por ID
        /// </summary>
        private void OrdenarPorId()
        {
            products.Sort((p1, p2) => p1.Id.CompareTo(p2.Id));
        }
    }
}
