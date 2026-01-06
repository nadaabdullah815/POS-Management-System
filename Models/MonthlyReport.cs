using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Models
{
    public class MonthlyReport
    {
        public int Month { get; set; }
        public int Year {  get; set; }
        public List<Invoice> Invoices { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
