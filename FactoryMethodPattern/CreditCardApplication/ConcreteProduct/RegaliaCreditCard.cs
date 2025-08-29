using FactoryMethodPattern.CreditCardApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.ConcreteProduct
{
    internal class RegaliaCreditCard : ICreditCard
    {
        public string GetCardType()
        {
            return "Regalia Credit Card";
        }
        public int GetCreditLimit()
        {
            return 100000;
        }
        public double GetAnnualCharge()
        {
            return 2000;
        }
    }
}
