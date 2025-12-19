using System;
namespace begin14
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введите длину окружности:");
            double L = Convert.ToInt32(Console.ReadLine());
            var R = L /(2* Math.PI);
            var S = Math.PI * Math.Pow(R, 2);
            Console.WriteLine("Радиус:" + R + "\n Площадь:" + S);


        }
    }
}
