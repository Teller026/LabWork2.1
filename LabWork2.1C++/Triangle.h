#pragma once
#include "Figure.h"

class Triangle : public Figure
{
public:
    Triangle(double x1, double y1, double x2, double y2, double x3, double y3);

    double perimeter();
    double S();
};