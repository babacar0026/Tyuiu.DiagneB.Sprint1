using System;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.DiagneB.Sprint1.Task3.V17.Lib
{
    public class DataService : ISprint1Task3V17
    {
        public bool Calculate(double value)
        {
            string str = value.ToString();
            int dotIndex = str.IndexOf(',');
            if (dotIndex == -1)
            {
                dotIndex = str.IndexOf('.');
            }
            if (dotIndex == -1)
            {
                return false;
            }
            string fracPart = str.Substring(dotIndex + 1);
            if (fracPart.Length < 3)
            {
                return false;
            }
            for (int i = 0; i < 3; i++)
            {
                if (fracPart[i] == '0')
                {
                    return true;
                }
            }
            return false;
        }
    }
}
