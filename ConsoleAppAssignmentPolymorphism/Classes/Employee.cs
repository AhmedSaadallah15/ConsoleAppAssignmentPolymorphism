using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Employee
    {

        public string? Name { get; set; }
        public int Age { get; set; }


        public Employee(string? name, int age)
        {
            Name = name;
            Age = age;
        }


        public virtual void Work()
        {
            Console.WriteLine("Employee is working");
        }

    }
}
