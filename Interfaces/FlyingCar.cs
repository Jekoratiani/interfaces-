using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class FlyingCar:IDrive,IFly
    {
     
        public void Drive()
        {
            Console.WriteLine("you can drive it");
        }

        public void Fly()
        {
            Console.WriteLine("you can fly with it too");
        }



    }
}
