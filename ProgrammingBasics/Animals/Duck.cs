using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics.Animals
{
    public class Duck : IAnimal // INHERITANCE implementing an interface
    {
        public void MakeSound()
        {
            Console.WriteLine("Quack!");
        }

        public void Move()
        {
            Console.WriteLine($"I'm a {this.GetType().Name}. I can swim, walk and fly...");
        }
    }
}
