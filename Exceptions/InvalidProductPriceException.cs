using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Exceptions
{
    internal class InvalidProductPriceException : Exception
    {
        public InvalidProductPriceException() : base("Price cannot be 0 or negative")
        { }
    }
}
