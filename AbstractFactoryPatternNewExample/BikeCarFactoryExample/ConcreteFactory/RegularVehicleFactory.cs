using AbstractFactoryPatternNewExample.BikeCarFactoryExample.ConcreteProduct;
using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Factory;
using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPatternNewExample.BikeCarFactoryExample.ConcreteFactory
{
    internal class RegularVehicleFactory : IVehicleFactory
    {
        public IBike CreateBike()
        {
            return new RegularBike();
        }

        public ICar CreateCar()
        {
            return new RegularCar();
        }
    }
}
