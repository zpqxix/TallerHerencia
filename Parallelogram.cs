using System;

namespace Geometry
{
    public class Parallelogram : Shape
    {
        public double A { get; set; }   // Side A
        public double B { get; set; }   // Base
        public double H { get; set; }   // Height

        public Parallelogram(string name, double a, double b, double h) : base(name)
        {
            A = a;
            B = b;
            H = h;
        }

        public override double GetArea()
        {
            return B * H;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
    }
}