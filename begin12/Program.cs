using System;
namespace begin12
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("сторона треугольника a:");
            Console.WriteLine("сторона треугольника b:");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            var c = Math.Sqrt( Math.Pow(a, 2) + Math.Pow(b, 2));
            var p = a + b + c;
            Console.WriteLine("Гипотенуза = " + c + "\n Периметр = " + p);
        }
    }
}