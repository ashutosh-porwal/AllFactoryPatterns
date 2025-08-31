using AbstractFactoryPattern;
using AbstractFactoryPattern.Abstractfactory;
using AbstractFactoryPattern.ConcreteFactory;

internal class Program
{
    private static void Main(string[] args)
    {
        IPaymentGatewayFactory paypalFactory = new PaypalFactory();
        var paypalCreditCardObject = paypalFactory.CreateCreditCardPayment();
        var paypalUpiObject = paypalFactory.CreateUpiPayment();

        paypalCreditCardObject.ProcessPayment(200.00m);
        paypalUpiObject.ProcessPayment(150.00m);

        IPaymentGatewayFactory stripeFactory = new StripeFactory();
        var stripeCreditCardObject = stripeFactory.CreateCreditCardPayment();
        var stripeUpiObject = stripeFactory.CreateUpiPayment();

        stripeCreditCardObject.ProcessPayment(300.00m);
        stripeUpiObject.ProcessPayment(250.00m);
    }
}