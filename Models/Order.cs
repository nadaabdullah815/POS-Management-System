using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Models
{
    public class Order
    {
        public Guid Id { get; private set; }
        public string CustomerName { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;
                foreach (var item in Items)
                {
                    total += item.TotalPrice;
                }
                return total;
            }
            set
            {
                TotalPrice = value;
            }
        }
        public DateTime CreatedAt { get; private set; }
        public Guid CreatedById { get; private set; }
        public Order()
        {
            Id = Guid.NewGuid();
            Items = new List<OrderItem>();
            CreatedAt = DateTime.Now;
        }
    }
}
