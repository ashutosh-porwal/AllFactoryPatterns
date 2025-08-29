using AbstractFactoryPattern.Abstractfactory;
using AbstractFactoryPattern.ConcreteProduct;
using AbstractFactoryPattern.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern.ConcreteFactory
{
    internal class PaypalFactory : IPaymentGatewayFactory
    {
        public ICreditCardPayment CreateCreditCardPayment()
        {
            return new PaypalCreditCard();
        }
        public IUpiPayment CreateUpiPayment()
        {
            return new PaypalUPI();
        }
    }
}
