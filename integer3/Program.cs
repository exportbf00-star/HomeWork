using System;
namespace integer3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введите байты:");
            double bt = Convert.ToDouble(Console.ReadLine());
            var kb = bt / 1024;
            Console.WriteLine(kb + " килобайт");
        }
    }
}