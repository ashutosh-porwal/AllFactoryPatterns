using FactoryMethodPattern.CreditCardApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.ConcreteProduct
{
    internal class TitaniumCreditCard : ICreditCard
    {
        public string GetCardType()
        {
            return "Titanium Credit Card";
        }
        public int GetCreditLimit()
        {
            return 100000;
        }
        public double GetAnnualCharge()
        {
            return 1000;
        }
    }
}
