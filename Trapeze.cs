using System;

namespace Geometry
{
    public class Trapeze : Shape
    {
        public double A { get; set; }   // Side A
        public double B { get; set; }   // Base B
        public double C { get; set; }   // Side C
        public double D { get; set; }   // Base D
        public double H { get; set; }   // Height

        public Trapeze(string name, double a, double b, double c, double d, double h) : base(name)
        {
            A = a;
            B = b;
            C = c;
            D = d;
            H = h;
        }

        public override double GetArea()
        {
            return (B + D) * H / 2;
        }

        public override double GetPerimeter()
        {
            return A + B + C + D;
        }
    }
}