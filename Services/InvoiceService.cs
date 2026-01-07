using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Mappers;
using Adavanced_programming_project.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Adavanced_programming_project.Services
{
    public class InvoiceService
    {
        private readonly IRepository<Invoice> _invoiceRepo;
       

        public InvoiceService(IRepository<Invoice> invoiceRepo)
        {
            _invoiceRepo = invoiceRepo;
        }

        public Invoice CreateInvoice(Order order)
        {
            if (order == null || order.Items.Count == 0)
                throw new TheOrderIsEmptyException();

            //use Mapper to convert an into an invoice
            var invoice = OrderInvoiceMapper.MapToInvoiceItem(order);

            _invoiceRepo.Add(invoice);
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
            sb.AppendLine($"TOTAL: {invoice.TotalPrice:C2}");
            sb.AppendLine("====================================");

            return sb.ToString();
        }

        public List<Invoice> GetAllInvoices()
        {
            return _invoiceRepo.GetAll();
        }

        public Invoice GetInvoiceById(Guid invoiceId)
        {
            var invoice = _invoiceRepo.GetById(invoiceId);

            if (invoice == null)
                throw new InvoiceNotFoundException();

            return invoice;
        }

       
        
    }
}
