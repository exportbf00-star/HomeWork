using System;
namespace integer30
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("число А:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("число B:");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("число С:");
            int c = Convert.ToInt32(Console.ReadLine());
            bool x = a < b && b < c;
            Console.WriteLine(x);
        }

    }

}

