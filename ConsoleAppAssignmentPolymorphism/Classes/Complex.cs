using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Complex
    {

        public int Real { get; set; }
        public int Imaginary { get; set; }

        public Complex(int real, int imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }



        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex (a.Real + b.Real , b.Imaginary + a.Imaginary);
        }



        public override string ToString()
        {
            return $" real is {Real} and the imaginary = {Imaginary}";
        }


    }
}
