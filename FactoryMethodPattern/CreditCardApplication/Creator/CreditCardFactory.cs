using FactoryMethodPattern.CreditCardApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.Creator
{
    public abstract class CreditCardFactory
    {
        protected abstract ICreditCard CreateCreditCard();

        public ICreditCard Create()
        {
            return CreateCreditCard();
        }
    }
}
