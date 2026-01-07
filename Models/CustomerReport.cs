using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Models
{
    public class CustomerReport
    {
        public string CustomerName { get; set; }
        public List<Invoice> Invoices { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
