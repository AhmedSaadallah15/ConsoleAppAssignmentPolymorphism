using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Calculator
    {

        public int Num1 { get; set; }
        public int Num2 { get; set; }


        public Calculator()
        {
        
        }

        public Calculator(int num1, int num2)
        {
            Num1 = num1;
            Num2 = num2;
        }


        public int Add(int x , int y)
        {
            int sum = x + y;


            return sum;
        }

        public int Add(int x, int y , int z)
        {
            int sum = x + y + z;


            return sum;
        }

        public double Add(double x, double y)
        {
            double sum = x + y;


            return sum;
        }

    }
}
