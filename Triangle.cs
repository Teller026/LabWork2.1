using System;

namespace Project
{
    class Triangle : Figure
    {
        public Triangle(double x1, double y1, double x2, double y2, double x3, double y3)
            : base(x1, y1, x2, y2, x3, y3)
        {
        }

        public double Perimeter()
        {
            double a = Dist(x1, y1, x2, y2);
            double b = Dist(x2, y2, x3, y3);
            double c = Dist(x3, y3, x1, y1);

            return a + b + c;
        }

        public double S()
        {
            double a = Dist(x1, y1, x2, y2);
            double b = Dist(x2, y2, x3, y3);
            double c = Dist(x3, y3, x1, y1);
            double p = Perimeter() / 2;

            return Math.Sqrt(
                p * (p - a) * (p - b) * (p - c)
            );
        }
    }
}