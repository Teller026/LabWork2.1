using System;
using Project.Module;

namespace Project
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Need some coordinates for triangle:");

            Console.Write("x1: ");
            double x1 = double.Parse(Console.ReadLine());
            Console.Write("y1: ");
            double y1 = double.Parse(Console.ReadLine());
            Console.Write("x2: ");
            double x2 = double.Parse(Console.ReadLine());
            Console.Write("y2: ");
            double y2 = double.Parse(Console.ReadLine());
            Console.Write("x3: ");
            double x3 = double.Parse(Console.ReadLine());
            Console.Write("y3: ");
            double y3 = double.Parse(Console.ReadLine());

            Triangle t = new Triangle(x1, y1, x2, y2, x3, y3);

            Console.WriteLine("\nResults:");
            Console.WriteLine("Perimeter: " + t.Perimeter());
            Console.WriteLine("S: " + t.S());
        }
    }
}