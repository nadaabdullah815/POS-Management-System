using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Repositories
{
    public class FileInvoiceRepository : IRepository<Invoice>
    {
        private readonly string _filePath;

        public FileInvoiceRepository()
        {
            _filePath = Path.Combine("Data", "Invoice.json");
            if (!Directory.Exists("Data"))
            {
                Directory.CreateDirectory("Data"); 
            }
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        public void Add(Invoice invoice)
        {
            var invoices = GetAll();
            invoices.Add(invoice);
            SaveAll(invoices);
        }

        public void Delete(Guid id)
        {
            var invoices = GetAll();
            invoices.RemoveAll(inv => inv.Id == id);
            SaveAll(invoices);
        }

        public List<Invoice> GetAll()
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Invoice>>(json) ?? new List<Invoice>();
        }

        public Invoice GetById(Guid id)
        {
            return GetAll().Find(inv => inv.Id == id);
        }

        public void Update(Invoice invoice)
        {
            var invoices = GetAll();
            var index = invoices.FindIndex(inv => inv.Id == invoice.Id);
            if (index != -1)
            {
                invoices[index] = invoice;
                SaveAll(invoices);
            }
        }


        private void SaveAll(List<Invoice> invoices)
        {
            var json = JsonSerializer.Serialize(invoices, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}
