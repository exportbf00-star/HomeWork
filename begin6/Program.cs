using System;
namespace begin6
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Длина ребра a:");
            Console.WriteLine("Длина ребра b:");
            Console.WriteLine("Длина ребра c:");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            int c = Convert.ToInt32(Console.ReadLine());
            var v = a * b * c;
            var s = 2 * (a * b + b * c + c * a);
            Console.WriteLine("Объём прямоугольного паралелепипеда:" + v);
            Console.WriteLine(" Площадь его поверхности:" + s);
        }
    }

}