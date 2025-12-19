using System;
namespace begin8
{
    class Program
    {
        static void Main() 
        {
            Console.WriteLine("число а:");
            Console.WriteLine("число b:");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            var x = (a + b) / 2;
            Console.WriteLine("Среднее значение этих чисел = " + x);
        }
    }
}