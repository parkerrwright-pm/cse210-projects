using System;
using System.Collections.Generic;
using Shapes;

class Program
{
    static void Main(string[] args)
    {
        var shapes = new List<Shape>
        {
            new Square("Red", 4),
            new Rectangle("Blue", 3, 5),
            new Circle("Green", 2)
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()}, Area: {shape.GetArea()}");
        }
    }
}