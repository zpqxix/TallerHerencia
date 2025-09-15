using System;

namespace Geometry
{
    public class Kite : Shape
    {
        public double A { get; set; }   // Side A
        public double B { get; set; }   // Side B
        public double D1 { get; set; }  // Diagonal 1
        public double D2 { get; set; }  // Diagonal 2

        public Kite(string name, double a, double b, double d1, double d2) : base(name)
        {
            A = a;
            B = b;
            D1 = d1;
            D2 = d2;
        }

        public override double GetArea()
        {
            return (D1 * D2) / 2;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
    }
}