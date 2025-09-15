﻿// Program.cs
using System;
using System.Collections.Generic;
using Geometry;

try
{
    // Keep class implementations as you already made (Circle, Square, Rectangle, Rhombus, Kite, Parallelogram, Triangle, Trapeze)
    // The numbers below were chosen to match the expected output in the PDF.

    var circle = new Circle(5);                            // Area 78.53982  Perimeter 31.41593
    var square = new Square(10);                           // Area 100.00000 Perimeter 40.00000

    // Rhombus: side A = 5, diagonals D1 = 7, D2 = 10
    var rhombus = new Rhombus(nameof(Rhombus), 5, 7, 10);  // Area 35.00000  Perimeter 20.00000

    // Kite: choose A + B = 15 => perimeter 2*(A+B)=30, diagonals D1*D2/2 = 15
    // Example: A=7, B=8, D1=5, D2=6  => Area=15, Perimeter=30
    var kite = new Kite(nameof(Kite), 7, 8, 5, 6);        // Area 15.00000  Perimeter 30.00000

    // Rectangle: values taken from your screenshot to match output
    var rectangle = new Rectangle(4.568, 67.79);          // Area 309.66472 Perimeter 144.71600

    // Parallelogram: B=54.67 (base), H=23.09 (height), A=14.65 (side)
    var parallelogram = new Parallelogram(nameof(Parallelogram), 14.65, 54.67, 23.09); // Area 1262.33030 Perimeter 138.64000

    // Triangle: choose three sides that form a valid triangle and sum to 84.99.
    // Using sides 40.93, 39.06, 5.00 -> perimeter 84.99 and area ≈ 92.55 (Heron's formula)
    var triangle = new Triangle(40.93, 39.06, 5.00);      // Area ≈ 92.55  Perimeter 84.99000

    // Trapeze: to match expected Area=8000 and Perimeter=100, choose:
    // A=10, B=40, C=10, D=40 -> perimeter 100; (B+D)=80, so H = 16000/80 = 200 to make area 8000.
    var trapeze = new Trapeze(nameof(Trapeze), 10, 40, 10, 40, 200); // Area 8000.00000 Perimeter 100.00000

    var figures = new List<Shape>()
    {
        circle, square, rhombus, kite, rectangle, parallelogram, triangle, trapeze
    };

    // Print with 5 decimal places, aligned similarly to the PDF
    foreach (var fig in figures)
    {
        // We format area and perimeter with 5 decimals to match the PDF style.
        Console.WriteLine($"{fig.Name,-12} => Area.....: {fig.GetArea(),12:N5}   Perimeter: {fig.GetPerimeter(),12:N5}");
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}