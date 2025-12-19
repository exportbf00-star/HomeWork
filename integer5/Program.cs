using System;
namespace integer5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("отрезок A:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("отрезок B:");
            int b = Convert.ToInt32(Console.ReadLine());
            var x = a / b;
            Console.WriteLine("в отрезке А помещается " + x + " отрезков В");
        }
    }
}

