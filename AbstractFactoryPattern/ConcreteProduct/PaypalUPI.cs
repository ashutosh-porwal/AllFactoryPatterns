using AbstractFactoryPattern.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern.ConcreteProduct
{
    internal class PaypalUPI : IUpiPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"PayPal: Processing UPI payment of {amount}");
        }
    }
}
