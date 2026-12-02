using MiniTienda.Enums;
using MiniTienda.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniTienda.Controllers
{
    internal class CartManager
    {
        public static CartManager? instance = null;
        readonly TasaCambio tasa = TasaCambio.Instancia;
        readonly List<Product> selectedProducts;
        float subtotal;
        float iva;
        float retencionIva;
        float igtf;
        float total;
        float totalUsd;
        int clientId;
        bool inBolivares;
        bool isSpecialClient;
        bool applyTaxRetention;

        public event Action? OnClientIdChange;
        public event Action? OnSaleCompleted;

        CartManager()
        {
            selectedProducts = new List<Product>();
            ClearCart();
        }

        public float Subtotal { get => subtotal; private set { subtotal = (float)Math.Round(value, 2); } }
        public float Iva { get => iva; private set { iva = (float)Math.Round(value, 2); } }
        public float RetencionIva { get => retencionIva; private set { retencionIva = (float)Math.Round(value, 2); } }
        public float Igtf { get => igtf; private set { igtf = (float)Math.Round(value, 2); } }
        public float Total { get => total; private set { total = (float)Math.Round(value, 2); } }
        public float TotalUsd { get => totalUsd; private set { totalUsd = (float)Math.Round(value, 2); } }
        public int ClientId { get => clientId; set { clientId = value; } }
        public bool InBolivares => inBolivares;
        public bool IsSpecialClient => isSpecialClient;
        public bool ApplyTaxRetention => applyTaxRetention;
        public string CurrencySymbol => inBolivares ? "Bs." : "$";
        public float ActiveRate => inBolivares && tasa.GetTasa() > 0f ? tasa.GetTasa() : 1f;

        public void SetClient(int _id)
        {
            clientId = _id;
            OnClientIdChange?.Invoke();
        }

        public static CartManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new CartManager();
                }
                return instance;
            }
        }

        internal bool ProductExist(Product product)
        {
            return selectedProducts.Any(u => u.Id == product.Id);
        }

        internal Product? SearchInCart(int id)
        {
            return selectedProducts.FirstOrDefault(p => p.Id == id);
        }

        public void RecalculateTotals()
        {
            if (selectedProducts.Count == 0)
            {
                Subtotal = 0f;
                Iva = 0f;
                RetencionIva = 0f;
                Igtf = 0f;
                Total = 0f;
                TotalUsd = 0f;
                return;
            }

            decimal subUsd = selectedProducts.Sum(p => (decimal)p.Price * p.Stock);
            decimal taxableUsd = selectedProducts.Where(p => !p.Exempt).Sum(p => (decimal)p.Price * p.Stock);
            decimal ivaBrutoUsd = taxableUsd * 0.16m;
            decimal retUsd = applyTaxRetention ? (ivaBrutoUsd * 0.75m) : 0m;
            decimal ivaNetoUsd = ivaBrutoUsd - retUsd;

            float currentRate = tasa.GetTasa();
            if (inBolivares && currentRate > 0f)
            {
                decimal rate = (decimal)currentRate;
                decimal subBs = subUsd * rate;
                decimal ivaBs = ivaNetoUsd * rate;
                decimal retBs = retUsd * rate;

                Subtotal = (float)subBs;
                Iva = (float)ivaBs;
                RetencionIva = (float)retBs;
                Igtf = 0f;
                Total = (float)(subBs + ivaBs);
                TotalUsd = (float)(subUsd + ivaNetoUsd);
            }
            else
            {
                inBolivares = false;
                decimal igtfUsd = (subUsd + ivaNetoUsd) * 0.03m;
                decimal finalUsd = subUsd + ivaNetoUsd + igtfUsd;

                Subtotal = (float)subUsd;
                Iva = (float)ivaNetoUsd;
                RetencionIva = (float)retUsd;
                Igtf = (float)igtfUsd;
                Total = (float)finalUsd;
                TotalUsd = (float)finalUsd;
            }
        }

        public void AddProduct(Product product)
        {
            if (product == null || product.Stock <= 0)
                return;

            var existing = SearchInCart(product.Id);
            if (existing != null)
            {
                existing.Stock += product.Stock;
                existing.Price = product.Price;
                existing.Exempt = product.Exempt;
                existing.Name = product.Name;
                existing.Type = product.Type;
            }
            else
            {
                selectedProducts.Add(product.Clone());
            }

            RecalculateTotals();
        }

        public void RemoveProduct(Product product)
        {
            if (product == null) return;
            selectedProducts.RemoveAll(p => p.Id == product.Id);
            RecalculateTotals();
        }

        public void SetTaxOptions(bool specialClient, bool taxRetention)
        {
            isSpecialClient = specialClient;
            applyTaxRetention = taxRetention;
            RecalculateTotals();
        }

        public bool ValidateCartStock(out string errorMessage)
        {
            errorMessage = string.Empty;
            if (selectedProducts.Count == 0)
            {
                errorMessage = "El carrito está vacío.";
                return false;
            }

            InventoryManager invMan = InventoryManager.Instance;
            foreach (var prod in selectedProducts)
            {
                var prodInInventory = invMan.BuscarProductoPorIdEnInventario(prod.Id);
                if (prodInInventory == null || prodInInventory.Status != ProductStatus.Available)
                {
                    errorMessage = $"El producto '{prod.Name}' (Código {prod.Id}) ya no está disponible en el inventario.";
                    return false;
                }

                if (prodInInventory.Stock < prod.Stock)
                {
                    errorMessage = $"Stock insuficiente para '{prod.Name}'. Disponible: {prodInInventory.Stock}, solicitado: {prod.Stock}.";
                    return false;
                }
            }

            return true;
        }

        public bool Finalizar()
        {
            if (!ValidateCartStock(out _))
                return false;

            InventoryManager invMan = InventoryManager.Instance;
            foreach (var prod in selectedProducts)
            {
                var prodInInventory = invMan.BuscarProductoPorIdEnInventario(prod.Id);
                if (prodInInventory != null)
                {
                    prodInInventory.Stock -= prod.Stock;
                }
            }

            invMan.SaveProductsToCsv();
            ClearCart();
            return true;
        }

        public void NotifySaleCompleted()
        {
            OnSaleCompleted?.Invoke();
        }

        public void ClearCart()
        {
            selectedProducts.Clear();
            clientId = 0;
            inBolivares = false;
            isSpecialClient = false;
            applyTaxRetention = false;
            Subtotal = 0f;
            Igtf = 0f;
            Iva = 0f;
            RetencionIva = 0f;
            Total = 0f;
            TotalUsd = 0f;
        }

        public bool ConvertToBs()
        {
            float tasaActual = tasa.GetTasa();
            if (tasaActual <= 0f)
                return false;

            inBolivares = true;
            RecalculateTotals();
            return true;
        }

        public void ConvertToDollars()
        {
            inBolivares = false;
            RecalculateTotals();
        }

        bool IsClean() => selectedProducts.Count == 0;

        public bool Clean => IsClean();

        public List<Product> GetProducts()
        {
            return selectedProducts;
        }
    }
}
