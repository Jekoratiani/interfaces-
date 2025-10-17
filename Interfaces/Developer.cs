using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Developer:IWorker
    {
        public void Work()
        {
            Console.WriteLine("he is working as a DeveloPer");
        }

        public int GetSallary()
        {
            return 5000;
        }


    }
}
