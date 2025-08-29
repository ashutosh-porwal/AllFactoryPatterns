using AbstractFactoryPattern.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern.ConcreteProduct
{
    internal class StripeCreditCard : ICreditCardPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Stripe: Processing credit card payment of {amount}");
        }
    }
}
