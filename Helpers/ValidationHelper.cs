using Adavanced_programming_project.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Helpers
{
    internal class ValidationHelper
    {
        private static readonly Regex nameRegex = new(@"^[^0-9]\w*$");
        private static readonly Regex passwordRegex = new(@"^(?=.*\d).{8,}$");
        public static void ValidateCategoryName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !nameRegex.IsMatch(name))
                throw new InvalidCategoryNameException();
        }
        public static void ValidateProductName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !nameRegex.IsMatch(name))
                throw new InvalidProductNameException();
        }
        public static void ValidationProductPrice(decimal price)
        {
            if (price <= 0)
                throw new InvalidProductPriceException();
        }
        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || !passwordRegex.IsMatch(password))
                throw new InvalidPasswordException();
        }
    }
}
