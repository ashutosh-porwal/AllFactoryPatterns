using AbstractFactoryPatternNewExample.BikeCarFactoryExample.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPatternNewExample.BikeCarFactoryExample.Factory
{
    internal interface IVehicleFactory
    {
        ICar CreateCar();
        IBike CreateBike();
    }
}
