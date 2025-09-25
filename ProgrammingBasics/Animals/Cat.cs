using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics.Animals
{
    public class Cat : IAnimal // INHERITANCE implementing an interface
    {
        public void MakeSound()
        {
            Console.WriteLine("Meow!");
        }

        public void Move()
        {
            Console.WriteLine($"I'm a {this.GetType().Name}. I can walk, climb and run");
        }

        public void FightOnTheRoofs()
        {
            Console.WriteLine("I'm fighting on the roofs");
        }
    }
}
