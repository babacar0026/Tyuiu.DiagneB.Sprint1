using Tyuiu.DiagneB.Sprint1.Task1.V29.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task1.V29;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введите b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Введите c: ");
        double c = double.Parse(Console.ReadLine());

        DataService service = new DataService();
        double result = service.Calculate(a, b, c);

        Console.WriteLine($"Результат: {result}");
    }
}
