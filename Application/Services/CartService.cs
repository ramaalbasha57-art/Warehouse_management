using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using warehousApp.Domain.Models;

namespace WarehouseApp1.Application.Services
{
    public class CartService
    {
        private readonly List<CartItem> _items = new();
        public IReadOnlyList<CartItem> Items => _items;
        // add item 
        public void Add(Product product, int quantity)
        {
            var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
            // هون اذا المنتج اصلا موجود بالسلة زود المية اذا ما موجود ضيف واحد 
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
        }
        // delete item 
        public void Remove(int productId)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
                _items.Remove(item);
        }
        // clear cart    
        public void Clear()
        {
            _items.Clear();
        }
        // get total price
        public decimal GetTotal()
        {
            return _items.Sum(i => i.Total);
        }

    }
}
