using System;
namespace boolean9
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введите число А:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите число В:");
            int b = Convert.ToInt32(Console.ReadLine());
            bool x = (a + b % 2) == 1;
            Console.WriteLine(x);
        }
    }
}