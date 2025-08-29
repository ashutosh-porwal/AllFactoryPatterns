using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.CreditCardApplication.Product
{
    public interface ICreditCard
    {
        string GetCardType();
        int GetCreditLimit();
        double GetAnnualCharge();
    }
}
