#include <iostream>
#include "Triangle.h"

using namespace std;

int main()
{
    double x1, y1, x2, y2, x3, y3;

    cout << "Need some coordinates for triangle:\n";
    cout << "x1: ";
    cin >> x1;
    cout << "y1: ";
    cin >> y1;
    cout << "x2: ";
    cin >> x2;
    cout << "y2: ";
    cin >> y2;
    cout << "x3: ";
    cin >> x3;
    cout << "y3: ";
    cin >> y3;

    Triangle t(x1, y1, x2, y2, x3, y3);

    cout << "\nResults:\n";
    cout << "Perimeter: " << t.perimeter() << endl;
    cout << "S: " << t.S() << endl;

    return 0;
}