using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services.Payments
{
    public class CreditCardPayment : IPaymentProcessor
    {
        public void Pay(Order order)
        {
            if (order.Items.Count == 0)
            {
                throw new PaymentFailedException("Order is empty");
            }
            if (order.TotalPrice > 10000)
            {
                throw new PaymentFailedException("Card limit exceeded");
            }
        }
    }
}
