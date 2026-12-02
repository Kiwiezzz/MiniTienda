using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MiniTienda.Controllers
{
    internal partial class InventoryManager
    {
        internal static List<Product> CombinarListaProduct(List<Product> listA, List<Product> listB)
        {
            var finalList = new List<Product>();
            var existingIds = new HashSet<int>();

            foreach (var product in listA)
            {
                if (product.Id != 0)
                    existingIds.Add(product.Id);
                finalList.Add(new Product(product));
            }

            foreach (var sourceProduct in listB)
            {
                var productB = new Product(sourceProduct);

                // Primero buscar coincidencia por nombre (insensible a mayúsculas/minúsculas) antes de reservar un nuevo ID
                var existingProduct = finalList.FirstOrDefault(p =>
                    string.Equals(p.Name.Trim(), productB.Name.Trim(), StringComparison.OrdinalIgnoreCase));

                if (existingProduct != null)
                {
                    if (existingProduct.Status == ProductStatus.Deleted)
                    {
                        existingProduct.Stock = productB.Stock;
                        existingProduct.Status = ProductStatus.Available;
                        existingProduct.Price = productB.Price;
                        existingProduct.Type = productB.Type;
                        existingProduct.Exempt = productB.Exempt;
                    }
                    else
                    {
                        existingProduct.Stock += productB.Stock;
                    }
                }
                else
                {
                    if (productB.Id <= 0 || existingIds.Contains(productB.Id))
                    {
                        productB.Id = GetNextAvailableId(existingIds);
                    }

                    existingIds.Add(productB.Id);
                    finalList.Add(productB);
                }
            }

            return finalList.OrderBy(p => p.Id).ToList();
        }

        public static int GetNextAvailableId(HashSet<int> existingIds)
        {
            int id = 1;
            while (existingIds.Contains(id))
            {
                id++;
            }
            return id;
        }

        public int ObtenerNuevoId()
        {
            int nuevoId = 1;
            while (products.Any(p => p.Id == nuevoId))
            {
                nuevoId++;
            }
            return nuevoId;
        }

        public List<Product>? LoadProductsFromCsvToList(string file)
        {
            var importedProducts = new List<Product>();
            bool firstNonEmptyLine = true;

            try
            {
                using (var reader = new StreamReader(file))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var values = CsvHelper.ParseLine(line);

                        if (firstNonEmptyLine)
                        {
                            firstNonEmptyLine = false;
                            if (values.Length == 7 && !int.TryParse(values[0].Trim(), out _) &&
                                values[0].Trim().Equals("id", StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }
                        }

                        if (values.Length != 7)
                        {
                            throw new FormatException($"Formato de fila inválido ({values.Length} columnas, se esperaban 7).");
                        }

                        int id = int.Parse(values[0].Trim(), CultureInfo.InvariantCulture);
                        string name = values[1].Trim();
                        int stock = int.Parse(values[2].Trim(), CultureInfo.InvariantCulture);
                        string type = values[3].Trim();
                        string statusStg = values[4].Trim();
                        ProductStatus status = ProductStatus.Available;
                        if (!string.IsNullOrEmpty(statusStg))
                        {
                            if (!Enum.TryParse<ProductStatus>(statusStg, ignoreCase: true, out status))
                            {
                                status = ProductStatus.Deleted;
                            }
                        }
                        float price = float.Parse(values[5].Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture);
                        bool exempt = bool.Parse(values[6].Trim());

                        Product product = new Product(id, name, stock, type, status, price, exempt);
                        importedProducts.Add(product);
                    }
                }

                if (importedProducts.Count == 0)
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                if (Environment.UserInteractive && Application.OpenForms.Count > 0)
                {
                    MessageBox.Show("Error al cargar productos desde el archivo CSV: " + ex.Message);
                }
                return null;
            }

            return importedProducts;
        }

        public bool ImportProducts(string file, bool overwrite)
        {
            try
            {
                var newProducts = LoadProductsFromCsvToList(file);

                if (newProducts != null && newProducts.Count > 0)
                {
                    if (overwrite)
                    {
                        products = newProducts;
                        SaveProductsToCsv();
                        return true;
                    }
                    else
                    {
                        products = CombinarListaProduct(products, newProducts);
                        SaveProductsToCsv();
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public static Product? BuscarProductoPorId(List<Product> productos, int id)
        {
            return productos.FirstOrDefault(p => p.Id == id);
        }

        public Product? BuscarProductoPorIdEnInventario(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }
    }
}
