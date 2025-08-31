using AbstractFactoryPatternNewExample.BikeCarFactoryExample.ConcreteFactory;
using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Factory;
using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Product;

namespace AbstractFactoryPatternNewExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IVehicleFactory vehicleFactory = new RegularVehicleFactory();
            IBike bike = vehicleFactory.CreateBike();
            ICar car = vehicleFactory.CreateCar();
            bike.DisplayInfo("Regular Bike", 80);
            car.DisplayInfo("Regular Car", 150);

            vehicleFactory = new SportVehicleFactory();
            IBike sportBike = vehicleFactory.CreateBike();
            ICar sportCar = vehicleFactory.CreateCar();
            sportBike.DisplayInfo("Sport Bike", 140);
            sportCar.DisplayInfo("Sport Car", 300);
        }
    }
}
