using FactoryMethodPattern.ConcreteCreator;
using FactoryMethodPattern.Creator;
using FactoryMethodPattern.CreditCardApplication.ConcreteCreator;
using FactoryMethodPattern.CreditCardApplication.Creator;
using FactoryMethodPattern.CreditCardApplication.Product;
using FactoryMethodPattern.Product;
using FactoryMethodPattern.SurveyApplication.ConcreteCreator;
using FactoryMethodPattern.SurveyApplication.Creator;
using FactoryMethodPattern.SurveyApplication.Product;

internal class Program
{
    private static void Main(string[] args)
    {
        //ShapeFactory shapeFactory = new CircleFactory();
        //IShape shape = shapeFactory.CreateShape();
        //shape.Draw();

        //CreditCardFactory creditCardFactory = new TitaniumCreditCardFactory();
        //ICreditCard creditCard = creditCardFactory.Create();
        //Console.WriteLine($"Card type is: {creditCard.GetCardType()}");
        //Console.WriteLine($"Credit limit is: {creditCard.GetCreditLimit()}");
        //Console.WriteLine($"Annual charges are: {creditCard.GetAnnualCharge()}");

        //creditCardFactory = new RegaliaCreditCardFactory();
        //creditCard = creditCardFactory.Create();
        //Console.WriteLine($"Card type is: {creditCard.GetCardType()}");
        //Console.WriteLine($"Credit limit is: {creditCard.GetCreditLimit()}");
        //Console.WriteLine($"Annual charges are: {creditCard.GetAnnualCharge()}");

        //creditCardFactory = new MoneyBackCreditCardFactory();
        //creditCard = creditCardFactory.Create();
        //Console.WriteLine($"Card type is: {creditCard.GetCardType()}");
        //Console.WriteLine($"Credit limit is: {creditCard.GetCreditLimit()}");
        //Console.WriteLine($"Annual charges are: {creditCard.GetAnnualCharge()}");

        SurveyFactory surveyFactory = new InterimSurveyFactory();
        ISurvey survey = surveyFactory.Create();
        Console.WriteLine($"Survey type is: {survey.GetSurveyType()}");
        survey.CreateSurvey();
        
        surveyFactory = new FinalSurveyFactory();
        survey = surveyFactory.Create();
        Console.WriteLine($"Survey type is: {survey.GetSurveyType()}");
        survey.CreateSurvey();
    }
}