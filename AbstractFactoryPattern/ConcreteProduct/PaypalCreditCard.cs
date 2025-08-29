using AbstractFactoryPattern.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern.ConcreteProduct
{
    internal class PaypalCreditCard : ICreditCardPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"PayPal: Processing credit card payment of {amount}");
        }
    }
}
