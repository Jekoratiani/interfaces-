using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Manager:IWorker
    {
        public void Work()
        {
            Console.WriteLine("he is working as a manager");
        }

        public int GetSallary()
        {
            return 3000;

        }



    }
}
