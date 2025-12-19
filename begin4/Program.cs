using System;
namespace begin4
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Диаметр:");
            int d = Convert.ToInt32(Console.ReadLine());
            double pi = Convert.ToDouble(3.14);
            var l = d * pi;
            Console.WriteLine("Длина окружности " + l);


        }
    }
}
    