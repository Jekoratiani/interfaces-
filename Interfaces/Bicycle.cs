using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Bicycle:IVehicle
    {
         public void Start()
        {
            Console.WriteLine("press on pedal");
        }

        public void Stop()
        {
            Console.WriteLine("press brakes and try not to fall over");
        }

    }
}
