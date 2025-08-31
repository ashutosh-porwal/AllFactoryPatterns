using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPatternNewExample.BikeCarFactoryExample.ConcreteProduct
{
    internal class RegularCar : ICar
    {
        public void DisplayInfo(string name, int speed)
        {
            Console.WriteLine($"Car Name: {name}, Speed: {speed} km/h");
        }
    }
}
