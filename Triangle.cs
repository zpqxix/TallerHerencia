using System;

namespace Geometry
{
    public class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double a, double b, double c) : base("Triangle")
        {
            SideA = a;
            SideB = b;
            SideC = c;
        }

        public override double GetArea()
        {
            double s = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC)); // Heron's formula
        }

        public override double GetPerimeter()
        {
            return SideA + SideB + SideC;
        }
    }
}