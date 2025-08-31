using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPatternNewExample.BikeCarFactoryExample.Product
{
    internal interface IBike
    {
        void DisplayInfo(string Name, int speed);
    }
}
