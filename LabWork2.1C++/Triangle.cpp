#include "Triangle.h"

Triangle::Triangle(double x1, double y1, double x2, double y2, double x3, double y3)
    : Figure(x1, y1, x2, y2, x3, y3) {
}

double Triangle::perimeter()
{
    double a = dist(x1, y1, x2, y2);
    double b = dist(x2, y2, x3, y3);
    double c = dist(x3, y3, x1, y1);

    return a + b + c;
}

double Triangle::S()
{
    double a = dist(x1, y1, x2, y2);
    double b = dist(x2, y2, x3, y3);
    double c = dist(x3, y3, x1, y1);

    double p = perimeter() / 2;
    return sqrt(p * (p - a) * (p - b) * (p - c));
}