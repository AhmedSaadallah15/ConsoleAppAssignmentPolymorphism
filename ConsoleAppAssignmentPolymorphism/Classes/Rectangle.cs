using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Rectangle
    {
        public int Width { get; set; }
        public int Height { get; set; }


        public Rectangle()
        {
          
        }

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }


        public Rectangle(int x)
        {
            Width = x;
            Height = x;
        }





    }
}
