using System;
namespace integer30
{
    class Program
    {
        static void Main()
        {
           
            Console.WriteLine("введите год:");
            int year = Convert.ToInt32(Console.ReadLine());
            int century;
            if (year % 100 == 0)
            {

                century = year / 100;
            }
            else
            {
                century = year / 100 + 1;

            }
            Console.WriteLine(century + " век");
        }
    }
}