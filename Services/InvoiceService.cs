using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Mappers;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adavanced_programming_project.Services
{
    public class InvoiceService
    {
        private readonly IRepository<Invoice> _invoiceRepository;

        public InvoiceService(IRepository<Invoice> invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public Invoice CreateInvoice(Order order)
        {
            if (order == null || order.Items.Count == 0)
                throw new TheOrderIsEmptyException();

            //use Mapper to convert an into an invoice
            var invoice = OrderInvoiceMapper.MapToInvoice(order);

            _invoiceRepository.Add(invoice);

            return invoice;
        }

        public string BuildInvoiceText(Invoice invoice)
        {
            var sb = new StringBuilder();

            sb.AppendLine("====================================");
            sb.AppendLine("            INVOICE");
            sb.AppendLine("====================================");
            sb.AppendLine($"Invoice ID     : {invoice.Id}");
            sb.AppendLine($"Customer Name  : {invoice.CustomerName}");
            sb.AppendLine($"Date           : {invoice.CreatedAt}");
            sb.AppendLine("------------------------------------");
            sb.AppendLine("Items:");
            sb.AppendLine("------------------------------------");

            foreach (var item in invoice.Items)
            {
                sb.AppendLine($"{item.ProductName}  x{item.Quantity}  = {item.TotalPrice:C2}");
            }

            sb.AppendLine("------------------------------------");
            sb.AppendLine($"TOTAL: {invoice.TotalAmount:C2}");
            sb.AppendLine("====================================");

            return sb.ToString();
        }

        public List<Invoice> GetAllInvoices()
        {
            return _invoiceRepository.GetAll();
        }
    }
}
