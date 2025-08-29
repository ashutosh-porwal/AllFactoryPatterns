using AbstractFactoryPattern;
using AbstractFactoryPattern.ConcreteFactory;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Using PayPal ===");
        var paypalProcessor = new PaymentPrecessor(new PaypalFactory());
        paypalProcessor.MakePayments();

        Console.WriteLine("=== Using Stripe ===");
        var stripeProcessor = new PaymentPrecessor(new StripeFactory());
        stripeProcessor.MakePayments();
    }
}