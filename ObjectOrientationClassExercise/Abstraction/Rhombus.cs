using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Abstraction
{
    internal class Rhombus : Shape
    {
        private double diagonal1;
        private double diagonal2;
        public override double GetArea()
        {
            return 0.5 * diagonal1 * diagonal2;
        }
    }
}
