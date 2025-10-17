using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Car:IVehicle
    {

       public void Start()
        {
            Console.WriteLine("engine has start sound");
        }

        public void Stop() 
        {
            Console.WriteLine("engine stops working");
        }


    }
}
