using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Dog:IAnimal
    {

        public void Speak()
        {
            Console.WriteLine("woof");
        }

        public void Eat()
        {
            Console.WriteLine("everithing fast as possible");
        }


    }
}
