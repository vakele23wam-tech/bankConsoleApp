using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Abstraction
{
    internal class AbstractionSample
    {
        public static void Run()
        {
            AbstractionSample.Run();
            Square square = new Square(6);

            double areaOfSquare = square.GetArea();

            Console.WriteLine($"Area of the square: {areaOfSquare}");

            Rectangle rect = new Rectangle(4, 2);

            double areaOfRectangle = rect.GetArea();

            Console.WriteLine($"Area of the rectangle: {areaOfRectangle}");

            Triangle tri = new Triangle(5, 10);

            double areaOfTriangle = tri.GetArea();

            Console.WriteLine($"Area of triangle: {areaOfTriangle}");
        }
    }
}
