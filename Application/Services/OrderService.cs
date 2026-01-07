using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;

namespace warehousApp.Application.Services
{
    public class OrderService
    {
        private readonly IRepostory<Order> _orderRepo;

        public OrderService (IRepostory<Order> orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public Order CreateOrder(List<CartItem> cartItems , string customerName)
        {

            var orders = _orderRepo.GetAll();

            var newOrder = new Order
            {
                Id = orders.Count == 0 ? 1 : orders.Max(o => o.Id) + 1,
                Date = DateTime.Now,
                CustomerName = customerName,
                Items = cartItems.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    Price = c.Price,
                    ProductName = c.ProductName,
                    Quantity = c.Quantity
                }).ToList(),
                TotalAmount = cartItems.Sum(c=>c.Total),
            };
            orders.Add(newOrder);
            _orderRepo.SaveAll(orders);
            return newOrder;  
           
        }
        public List<Order> GetAll()
        {
            return _orderRepo.GetAll();
        }



    }
}
