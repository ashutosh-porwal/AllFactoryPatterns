using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFactoryPattern
{
    public class Square : IShape
    {
        public void Draw() => Console.WriteLine("Drawing a Square");
    }
}
