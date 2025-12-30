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
        public Guid CashierId { get; set; }
        public string CustomerName { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public List<InvoiceItem> Items { get; set; }
        //public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
        public decimal TotalAmount
        {
            get
            {
                return Items.Sum(i => i.TotalPrice);
            }
            set;
        }
        public Invoice() { }
        public Invoice(Guid orderId)
        {
            Id = orderId;
            CreatedAt = DateTime.Now;
            Items = new List<InvoiceItem>();
        }
        public Invoice(string customerName) : this()
        {
            CustomerName = customerName;
        }

    }
}
