using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics.Animals
{
    public class Dog : IAnimal // INHERITANCE implementing an interface
    {
        public void MakeSound()
        {
            Console.WriteLine("Woof!");
        }

        public void Move()
        {
            Console.WriteLine($"I'm a {this.GetType().Name}. I can walk and run");
        }
    }
}
