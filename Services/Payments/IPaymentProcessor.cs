using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services.Payments
{
    internal interface IPaymentProcessor
    {
        void Pay(Order order);
    }
}
