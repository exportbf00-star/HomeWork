using System;
namespace begin7
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Радиус окружности:");
            double r = Convert.ToInt32(Console.ReadLine());
            var l = 2 * Math.PI * r;
            var s = Math.PI * Math.Pow(r, 2);
            Console.WriteLine("Длина окружности =" + l);
            Console.WriteLine("Площадь окружности =" + s);
        }
    }
}
