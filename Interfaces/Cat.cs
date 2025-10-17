using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class Cat : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("meow");
        }

        public void Eat()
        {
            Console.WriteLine("same but slower");
        }



    }
}
