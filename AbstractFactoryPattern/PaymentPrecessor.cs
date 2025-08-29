using AbstractFactoryPattern.Abstractfactory;
using AbstractFactoryPattern.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern
{
    internal class PaymentPrecessor
    {
        private readonly ICreditCardPayment _creditCardPayment;
        private readonly IUpiPayment _upiPayment;

        public PaymentPrecessor(IPaymentGatewayFactory factory)
        {
            _creditCardPayment = factory.CreateCreditCardPayment();
            _upiPayment = factory.CreateUpiPayment();
        }

        public void MakePayments()
        {
            _creditCardPayment.ProcessPayment(100.00m);
            _upiPayment.ProcessPayment(50.00m);
        }
    }
}
