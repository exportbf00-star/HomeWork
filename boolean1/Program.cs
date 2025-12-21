using System;
namespace boolean1
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введите число:");
            int a = Convert.ToInt32(Console.ReadLine());
            bool x = a > 0;
            Console.WriteLine(x);
        }
    }
}