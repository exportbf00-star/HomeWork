using System;
namespace begin15
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Площадь круга:");
            double S = double.Parse(Console.ReadLine());
            double R = Math.Sqrt(S / Math.PI);
            var D = 2 * R;
            var L = 2 * Math.PI * R;
            Console.WriteLine("Диаметр окружности = " + D +  "\nДлина окружности = "+L);

        }
    }
}