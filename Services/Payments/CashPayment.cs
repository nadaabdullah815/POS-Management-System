using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services.Payments
{
    public class CashPayment : IPaymentProcessor
    {
        public void Pay(Order order)
        {
            if (order.Items.Count == 0)
            {
                throw new PaymentFailedException("Order is empty");
            }
        }
    }
}
