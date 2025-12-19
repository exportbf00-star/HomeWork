using System;
namespace integer2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введите массу в кг:");
            double kg = Convert.ToInt32(Console.ReadLine());
            var tonn = kg / 1000;
            Console.WriteLine(tonn + " тонн");
        }
    }
}