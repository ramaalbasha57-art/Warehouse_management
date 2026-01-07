using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;

namespace warehousApp.Application.Services
{
    public class ReportService
    {
        private readonly IRepostory<Order> _ordersRepo;
        public ReportService (IRepostory<Order> ordersRepo)
        {
            _ordersRepo = ordersRepo;
        }
        // view Report list  by Date 
        public List<Order> GetMonthlySales(int year , int month)
        {
            var orders = _ordersRepo.GetAll();

            return orders 
                .Where(o => o.Date.Year == year && o.Date.Month == month).ToList();
        }
        // veiw Report by customer name 
        public List<Order> GetReportByCustomerName(string name) { 
        
        return _ordersRepo.GetAll()
                // طلع الأسم لو كانت الأحرف كبيرة او صغيرة 
            .Where(o=> o.CustomerName .Contains(name , StringComparison.OrdinalIgnoreCase)).ToList();
        
        }
        // جيب الناتج النهاءي للطلبات و التقارير 
        public decimal GetMonthlyTotal(int year, int month) { 
        return GetMonthlySales (year, month).Sum(o=> o.TotalAmount);
        
        
        }


    }
}
