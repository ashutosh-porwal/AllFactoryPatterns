using FactoryMethodPattern.CreditCardApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.ConcreteProduct
{
    internal class MoneyBackCreditCard : ICreditCard
    {
        public string GetCardType()
        {
            return "MoneyBack Credit Card";
        }
        public int GetCreditLimit()
        {
            return 50000;
        }
        public double GetAnnualCharge()
        {
            return 500;
        }
    }
}
