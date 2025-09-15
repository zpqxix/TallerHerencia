using System;

namespace Geometry
{
    public class Rhombus : Shape
    {
        public double A { get; set; }   // Side length
        public double D1 { get; set; }  // Diagonal 1
        public double D2 { get; set; }  // Diagonal 2

        public Rhombus(string name, double a, double d1, double d2) : base(name)
        {
            A = a;
            D1 = d1;
            D2 = d2;
        }

        public override double GetArea()
        {
            return (D1 * D2) / 2;
        }

        public override double GetPerimeter()
        {
            return 4 * A;
        }
    }
}