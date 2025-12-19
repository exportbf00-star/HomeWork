using System;
namespace begin5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Длина ребра куба:");
            int a = Convert.ToInt32(Console.ReadLine());
            var v = Math.Pow(a, 3);
            var s = 6 * Math.Pow(a, 2);
            Console.WriteLine("Объём куба=" + v);
            Console.WriteLine("Площадь поверхности куба=" + s);
        }
    }
}
