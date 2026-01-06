using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Models;
using Adavanced_programming_project.Models.@enum;
using Adavanced_programming_project.Services.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services
{
    internal class CheckoutService
    {
        private readonly InvoiceService _invoiceService;
        public CheckoutService(InvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }
        public Invoice Checkout(Order order, PaymentType paymentType)
        {
            IPaymentProcessor paymentProcessor;
            switch (paymentType)
            {
                case PaymentType.CreditCard:
                    paymentProcessor = new CreditCardPayment();
                    break;
                case PaymentType.Cash:
                    paymentProcessor = new CashPayment();
                    break;
                default:
                    throw new PaymentFailedException("Invalid payment type");
            }
            paymentProcessor.Pay(order);
            return _invoiceService.CreateInvoice(order);
        }
    }
}
