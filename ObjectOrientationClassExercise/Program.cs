using ObjectOrientationClassExercise.Abstraction;
using ObjectOrientationClassExercise.Encapsultion;

namespace ObjectOrientationClassExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {    
                // List<Shape> ToyBox = new List<Shape>();
           // ToyBox.Add();
            // EncapsulationSample encapsulationSample = new EncapsulationSample();
            EncapsulationSample.Run();
           Square square = new Square(6);

           double areaOfSquare = square.GetArea();

            Console.WriteLine($"Area of the square: {areaOfSquare}");

            Rectangle rect = new Rectangle(4,2);

            double areaOfRectangle = rect.GetArea();

            Console.WriteLine($"Area of the rectangle: {areaOfRectangle}");

            Triangle tri = new Triangle(5, 10);

            double areaOfTriangle = tri.GetArea();

            Console.WriteLine($"Area of triangle: {areaOfTriangle}");
        }
    }
}