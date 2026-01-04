using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Models
{
    public sealed class Invoice
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string CustomerName { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public IReadOnlyList<InvoiceItem> Items => _items;
        private readonly List<InvoiceItem> _items;

        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);

        public void AddItem(InvoiceItem item)
        {
            _items.Add(item);
        }


        public Invoice (Guid orderId, string customerName)
        {
            Id = orderId;
            CustomerName = customerName;
            CreatedAt = DateTime.Now;
            _items = new List<InvoiceItem> ();
        }
        
        public Invoice()
        {
            _items = new List<InvoiceItem>();
        }

    }
}
