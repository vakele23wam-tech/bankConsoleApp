using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Abstraction
{
    internal class Square : Shape
    {
        double length;
        public Square(double length)
        {
            this.length = length;
        }
        

        public override double GetArea() 
            // override means that this method is providing a specific implementation of the abstract method defined in the base class Shape
        {
            // Implement the logic to calculate the area of a square
            // For example, if you have a side length, you can return sideLength * sideLength
            return length * length; 
        }
    }
}
