using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Tyuiu.DiagneB.Sprint1.Task0.V29.Lib;

//ЗАДАНИЕ
//Написать программу, которая вычисляет выражение 2*9+7*2 и печатает результат на экране.

namespace Tyuiu.DiagneB.Sprint1.Task0.V29
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнил: Диань Б. | ИБКСб-26-1";
            Console.WriteLine("
***************************************************************************
");
            Console.WriteLine("
* Спринт #1                                                               *
");
            Console.WriteLine("
* Тема: Базовые навыки работы в C#                                        *
");
            Console.WriteLine("
* Задание #0                                                              *
");
            Console.WriteLine("
* Вариант #29                                                             *
");
            Console.WriteLine("
* Выполнил: Диань Бабакар | ИБКСб-26-1                                    *
");
            Console.WriteLine("
***************************************************************************
");
            Console.WriteLine("
* УСЛОВИЕ:                                                                *
");
            Console.WriteLine("
* Написать программу, которая вычисляет выражение 2*9+7*2                 *
");
            Console.WriteLine("
* и печатает результат на экране.                                         *
");
            Console.WriteLine("
*                                                                         *
");
            Console.WriteLine("
***************************************************************************
");
            Console.WriteLine("
* ИСХОДНЫЕ ДАННЫЕ:                                                        *
");
            Console.WriteLine("
***************************************************************************
");
            Console.WriteLine("
* Выражение: 2 * 9 + 7 * 2                                                *
");
            Console.WriteLine("
***************************************************************************
");
            Console.WriteLine("
* РЕЗУЛЬТАТ:                                                              *
");
            Console.WriteLine("
***************************************************************************
");

            Console.WriteLine(ds.Calculate());

            Console.ReadLine();
        }
    }
}
