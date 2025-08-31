using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPatternNewExample.BikeCarFactoryExample.ConcreteProduct
{
    internal class SportsCar : ICar
    {
        public void DisplayInfo(string Name, int speed)
        {
            Console.WriteLine($"Car Name: {Name}, Speed: {speed} km/h");
        }
    }
}
