using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Rectangle:IShape
    {
        public double height;
        public double width;

        public Rectangle(double height, double width )
        {
            this.height = height;
            this.width = width;
        }

        public  double CalculateArea()
        {
            return height * width;
        }

        public double CalculatePerimeter()
        {
            return height * 2 + width * 2;
        }



    }
}
