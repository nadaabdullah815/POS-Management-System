using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services
{
    public class ReportService
    {
        private readonly IRepository<Invoice> _invoiceRepo;

        public ReportService(IRepository<Invoice> invoiceRepo)
        {
            _invoiceRepo = invoiceRepo;
        }

        //**********MonthlyReport**********
        public MonthlyReport GetMonthlyReport(int month, int year)
        {
            if (month < 1 || month > 12)
                throw new ArgumentException("Invalid month. Month must be between 1 and 12.");

            
            if (year < 2000)
                throw new ArgumentException("Year is too old.");

            var now = DateTime.Now;

           
            if (year > now.Year || (year == now.Year && month > now.Month))
                throw new ArgumentException("You cannot generate a report for a future date.");


            var invoices = _invoiceRepo.GetAll()
                .Where(i => i.CreatedAt.Month == month &&
                i.CreatedAt.Year == year)
                .ToList();

            var totalRevenue = invoices.Sum(i => i.TotalPrice);

            return new MonthlyReport
            {
                Month = month,
                Year = year,
                Invoices = invoices,
                TotalRevenue = totalRevenue
            };
        }
        public string BuildMonthlyReportText(MonthlyReport report)
        {
            var sb = new StringBuilder();

            sb.AppendLine("====================================");
            sb.AppendLine("         MONTHLY REPORT");
            sb.AppendLine("====================================");
            sb.AppendLine($"Month : {report.Month}");
            sb.AppendLine($"Year  : {report.Year}");
            sb.AppendLine($"Total Invoices : {report.Invoices.Count}");
            sb.AppendLine("------------------------------------");


            foreach (var invoice in report.Invoices)
            {
                AppendInvoiceDetails(sb, invoice);
            }

            sb.AppendLine($"TOTAL REVENUE : {report.TotalRevenue:C2}");
            sb.AppendLine("====================================");


            return sb.ToString();
        }
          
        //********ReportCustomer********

        public CustomerReport GetCustomerReport(string customerName)
        {
            var invoices = _invoiceRepo.GetAll()
             .Where(i => i.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
             .ToList();

            return new CustomerReport
            {
                CustomerName = customerName,
                Invoices = invoices,
                TotalAmount = invoices.Sum(i => i.TotalPrice),
            };
        }

        public string BuildCustomerReport(CustomerReport report)
        {
            var sb = new StringBuilder();

            sb.AppendLine("====================================");
            sb.AppendLine("        CUSTOMER REPORT");
            sb.AppendLine("====================================");
            sb.AppendLine($"Customer Name : {report.CustomerName}");
            sb.AppendLine($"Invoices Count: {report.Invoices.Count}");
            sb.AppendLine("------------------------------------");

            foreach (var invoice in report.Invoices)
            {
                AppendInvoiceDetails(sb, invoice);
            }

            sb.AppendLine($"TOTAL AMOUNT : {report.TotalAmount:C2}");
            sb.AppendLine("====================================");

            return sb.ToString();

        }  

        //Method Print Details
        private void AppendInvoiceDetails(StringBuilder sb, Invoice invoice)
        {
            sb.AppendLine($"Invoice ID    : {invoice.Id}");
            sb.AppendLine($"Customer Name : {invoice.CustomerName}");
            sb.AppendLine($"Date          : {invoice.CreatedAt}");
            sb.AppendLine("Items:");

            foreach (var item in invoice.Items)
            {
                sb.AppendLine(
                    $"- {item.ProductName} | Qty: {item.Quantity} | " +
                    $"Unit: {item.UnitPrice:C2} | Total: {item.TotalPrice:C2}"
                );
            }

            sb.AppendLine($"Invoice Total : {invoice.TotalPrice:C2}");
            sb.AppendLine("------------------------------------");
        }

    }
}
