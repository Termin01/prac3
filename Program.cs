using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        double result = 0;

        for (int i = 1; i <= 10; i++)
        {
            result += i * Math.Pow(x, 11 - i);
        }

        result += 11;

        Console.WriteLine("Результат = " + result);
    }
}