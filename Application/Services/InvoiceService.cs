using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using warehousApp.Domain.Models;

namespace warehousApp.Application.Services
{
    public sealed class InvoiceService
    {
        public string GenerateInvoice(Order order)
        {
            var sb = new StringBuilder();

            sb.AppendLine("========== Invoice ========== ");
            sb.AppendLine($"Order Id : {order.Id} ");
            sb.AppendLine($"CustomerName : {order.CustomerName} ");
            sb.AppendLine($"Date : {order.Date} ");
            sb.AppendLine("------------------------------");
            foreach (var item in order.Items)
            {
                sb.AppendLine($"{item.ProductName} | {item.Quantity} X {item.Price} $ = {item.Total} $");

            }

            sb.AppendLine("------------------------------");
            sb.AppendLine($"ToTal : {order.TotalAmount} $");
            sb.AppendLine("------------------------------");
            sb.AppendLine($"thank you ...... ");
            return sb.ToString();



        }



    }
}
