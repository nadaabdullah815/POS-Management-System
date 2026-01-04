using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Exceptions
{
    internal class InvoiceNotFoundException : Exception
    {
        public InvoiceNotFoundException() : base("Invoice Not Found! ") 
        {

        }
        
    }
}
