using System;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.DiagneB.Sprint1.Task3.V17.Lib
{
    public class DataService : ISprint1Task3V17
    {
        public bool ZeroCheck(double number)
        {
            number = Math.Abs(number);
            int intPart = (int)number;
            double frac = number - intPart;

            int d1 = (int)(frac * 10) % 10;
            int d2 = (int)(frac * 100) % 10;
            int d3 = (int)(frac * 1000) % 10;

            return (d1 == 0) || (d2 == 0) || (d3 == 0);
        }
    }
}
