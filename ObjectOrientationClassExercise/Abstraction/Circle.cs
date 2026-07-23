using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Abstraction
{
    internal class Circle : Shape
    {
        private double radius;
    
        public Circle(double diameter)
        {
            this.radius = diameter / 2;
        }
        //how can i create a consttructor that had a diameter? e.g 
        public override double GetArea()
        {
            return Math.PI * radius * Math.Pow(radius,2);
             // foreach (var shape in ShapeFactory.Shapes)
           //(Console.WriteLine($"The area of the {shape.GetType().Name} is: {shape.GetArea()}"));
           // return 0;

            //get total area of all shapes in the ShapeFactory.how is it done? totalArea = 0; foreach (var shape in ShapeFactory.Shapes) { totalArea += shape.GetArea(); } return totalArea;
            // eg
        }
    }
}
