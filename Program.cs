using System;

namespace Project
{
    class Program
    {
        static void Main()
        {
            double x1, y1, x2, y2, x3, y3;

            Console.WriteLine("Need some coordinates for triangle:");

            Console.Write("x1: ");
            x1 = double.Parse(Console.ReadLine());
            Console.Write("y1: ");
            y1 = double.Parse(Console.ReadLine());
            Console.Write("x2: ");
            x2 = double.Parse(Console.ReadLine());
            Console.Write("y2: ");
            y2 = double.Parse(Console.ReadLine());
            Console.Write("x3: ");
            x3 = double.Parse(Console.ReadLine());
            Console.Write("y3: ");
            y3 = double.Parse(Console.ReadLine());

            Triangle t = new Triangle(x1, y1, x2, y2, x3, y3
            );

            Console.WriteLine("\nResults:");
            Console.WriteLine(
                "Perimeter: " + t.Perimeter()
            );
            Console.WriteLine(
                "S: " + t.S()
            );
        }
    }
}