using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleFactoryPattern
{
    public class ShapeFactory
    {
        public IShape CreateShape(string shapeType)
        {
            return shapeType.ToLower() switch
            {
                "circle" => new Circle(),
                "square" => new Square(),
                _ => throw new ArgumentException("Invalid shape type")
            };
        }
    }
}
