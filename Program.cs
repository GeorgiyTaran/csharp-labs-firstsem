using System;
namespace Lab1;
class Lab1
{
    static void Main()
    {
        const double PI = Math.PI;
        const double E = Math.E;
        double a;
        double b;

        while (true)
        {
            Console.WriteLine("Введите число a:");
            if (double.TryParse(Console.ReadLine(), out a))
            {
                break;
            }
            Console.WriteLine("Ошибка! Введите число.");
        }
        while (true)
        {
            Console.WriteLine("Введите число b:");
            if (double.TryParse(Console.ReadLine(), out b))
            {
                if (b >= 0 && b + 2 > 0)
                {
                    break;
                }
                Console.WriteLine("Ошибка! Значение b не подходит для формулы.");
            }
            else
            {
                Console.WriteLine("Ошибка! Введите число.");
            }
        }
        double res = -4 * Math.Pow(Math.Sin(3 * a), 3) + Math.Sqrt(b) / Math.Log(b + 2, E);
        Console.WriteLine("Ваш результат: " + Math.Round(res, 2));
        Console.ReadKey();
    }
}