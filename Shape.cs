namespace Geometry
{
    // Abstract base class for all geometric shapes
    public abstract class Shape
    {
        public string Name { get; set; }

        protected Shape(string name)
        {
            Name = name;
        }

        // Abstract methods for area and perimeter
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public override string ToString()
        {
            return $"{Name}\n\tArea.............: {GetArea(),10:N2}\n\tPerimeter........: {GetPerimeter(),10:N2}";
        }
    }
}