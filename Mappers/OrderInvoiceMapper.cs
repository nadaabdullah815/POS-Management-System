using Adavanced_programming_project.Models;
using System.Linq;

namespace Adavanced_programming_project.Mappers
{
    public class OrderInvoiceMapper
    {  
        // create a new invoice based on the request
        public static Invoice MapToInvoiceItem(Order order)
        {
            var invoice = new Invoice(order.Id , order.CustomerName);

            // Add each order item to the invoice
         foreach (var orderItem in order.Items)
            {
                var invoiceItem = MapToInvoiceItem(orderItem);
                invoice.Items.Add(invoiceItem);
            }

            return invoice;
        }

        //convert each item in the order to an invoice item
        public static InvoiceItem MapToInvoiceItem(OrderItem orderItem)
        {
            return new InvoiceItem
            {
                ProductId = orderItem.ProductId,
                ProductName = orderItem.ProductName,
                UnitPrice = orderItem.UnitPrice,
                Quantity = orderItem.Quantity
            };
        }
    }
}


