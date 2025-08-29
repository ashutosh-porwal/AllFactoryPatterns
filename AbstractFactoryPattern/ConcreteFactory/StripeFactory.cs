using AbstractFactoryPattern.Abstractfactory;
using AbstractFactoryPattern.ConcreteProduct;
using AbstractFactoryPattern.Product;

namespace AbstractFactoryPattern.ConcreteFactory
{
    internal class StripeFactory : IPaymentGatewayFactory
    {
        public ICreditCardPayment CreateCreditCardPayment()
        {
            return new StripeCreditCard();
        }
        public IUpiPayment CreateUpiPayment()
        {
            return new StripeUpi();
        }
    }
}
