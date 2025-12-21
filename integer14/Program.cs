using System;
namespace integer14
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введите трехзначное число:");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = x % 10 * 100;
            int z = x / 10;
            int s = y += z;
            Console.WriteLine(s);
        }
    }
}
