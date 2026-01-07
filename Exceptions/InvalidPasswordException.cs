using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Exceptions
{
    internal class InvalidPasswordException : Exception
    {
        public InvalidPasswordException() : base("Password must be at least 8 characters and contain at least one number.") { }
    }
}
