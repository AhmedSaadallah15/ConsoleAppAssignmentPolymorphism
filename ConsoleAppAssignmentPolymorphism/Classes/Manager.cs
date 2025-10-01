using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Manager : Employee 
    {
        public Manager(string? name, int age) : base(name, age)
        {
        }

        public override void Work()
        {
            Console.WriteLine("Manager is working");
        }


    }
}
