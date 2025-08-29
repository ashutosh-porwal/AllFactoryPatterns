using FactoryMethodPattern.CreditCardApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.ConcreteProduct
{
    internal class PlatinumCreditCard : ICreditCard
    {
        public string GetCardType()
        {
            return "Platinum Credit Card";
        }
        public int GetCreditLimit()
        {
            return 75000;
        }
        public double GetAnnualCharge()
        {
            return 750;
        }
    }
}
