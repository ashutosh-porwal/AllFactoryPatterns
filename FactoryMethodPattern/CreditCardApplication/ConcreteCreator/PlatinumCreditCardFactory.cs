using FactoryMethodPattern.CreditCardApplication.ConcreteProduct;
using FactoryMethodPattern.CreditCardApplication.Creator;
using FactoryMethodPattern.CreditCardApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.ConcreteCreator
{
    internal class PlatinumCreditCardFactory : CreditCardFactory
    {
        protected override ICreditCard CreateCreditCard()
        {
            return new PlatinumCreditCard();
        }
    }
}
