using System;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.DiagneB.Sprint1.Task6.V13.Lib
{
    public class DataService : ISprint1Task6V13
    {
        public bool Calculate(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return true;
            }

            for (int i = 1; i < text.Length; i++)
            {
                if (char.ToLower(text[i]) < char.ToLower(text[i - 1]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
