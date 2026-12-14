using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Helpers
{
    public class CartItem
    {
        public Products Product { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal => Product.FinalPrice * Quantity;
    }

    public static class CartHelper
    {
        public static List<CartItem> Items { get; } = new List<CartItem>();

        public static void AddProduct(Products product)
        {
            var existing = Items.FirstOrDefault(i => i.Product.ProductID == product.ProductID);
            if (existing != null)
            {
                if (existing.Quantity < product.StockQuantity)
                    existing.Quantity++;
            }
            else if (product.StockQuantity > 0)
            {
                Items.Add(new CartItem { Product = product, Quantity = 1 });
            }
        }

        public static void RemoveProduct(int productId)
        {
            var item = Items.FirstOrDefault(i => i.Product.ProductID == productId);
            if (item != null) Items.Remove(item);
        }

        public static void Clear() => Items.Clear();

        public static int TotalCount => Items.Sum(i => i.Quantity);

        public static decimal TotalAmount => Items.Sum(i => i.SubTotal);
    }
}
