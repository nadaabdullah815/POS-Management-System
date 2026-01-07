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
        public List<InvoiceItem> Items {  get; private set; }

        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);



        public Invoice (Guid orderId, string customerName)
        {
            Id = orderId;
            CustomerName = customerName;
            CreatedAt = DateTime.Now;
            Items = new List<InvoiceItem> ();
        }
        
        public Invoice()
        {
            Items = new List<InvoiceItem>();
        }

    }
}
