using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Circle:IShape
    {

        public double radius;


        public Circle(double radius)
        {
            this.radius = radius;
        }

        public double CalculateArea()
        {
            return radius * radius * 3.14;
        }

        public double CalculatePerimeter()
        {
            return radius * 3.14 * 2;
        }


    }
}
