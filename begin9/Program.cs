using System;
namespace begin9
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("первое не отрицательное число:");
            Console.WriteLine("второе не отрицательное число:");
            double a = Convert.ToInt32(Console.ReadLine());
            double b = Convert.ToInt32(Console.ReadLine());
            var g = Math.Sqrt(a * b);
            Console.WriteLine("Среднее геометрическое значение:" + g);
        }
    }
}

