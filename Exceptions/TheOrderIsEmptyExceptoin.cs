using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Exceptions
{
    internal class TheOrderIsEmptyException : Exception
    {
        public TheOrderIsEmptyException() : base("Order is empty. Can't create invoice.")
        {
        }
    }
}
