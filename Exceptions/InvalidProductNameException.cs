using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Exceptions
{
    internal class InvalidProductNameException : Exception
    {
        public InvalidProductNameException() : base("Product name is invalid. It cannot be empty or biginnig with number.") 
        { }
    }
}
