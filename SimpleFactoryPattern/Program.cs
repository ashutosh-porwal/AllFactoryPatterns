using SimpleFactoryPattern;

public class Program
{
    private static void Main(string[] args)
    {
        var factory = new ShapeFactory();
        IShape circle = factory.CreateShape("circle");
        circle.Draw();

        IShape square = factory.CreateShape("square");
        square.Draw();
    }
}