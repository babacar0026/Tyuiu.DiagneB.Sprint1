using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DiagneB.Sprint2.Task0.V15.Lib
{
    public class DataService : ISprint2Task0V15
    {
        public bool[] Calculate(int x, int y)
        {
            bool[] res = new bool[6];

            res[0] = x == y;       // False (3105 == 275)
            res[1] = x <= y;       // False (3105 <= 275)
            res[2] = x > y;        // True (3105 > 275)
            res[3] = x >= y;       // True (3105 >= 275)
            res[4] = x < y;        // False (3105 < 275)
            res[5] = y > x;        // False (275 > 3105)

            return res;
        }
    }
}
