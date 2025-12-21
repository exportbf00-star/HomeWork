using System;
namespace integer24
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введите день года:");
            int day = Convert.ToInt32(Console.ReadLine());
            int x = day % 7;
            if (x == 0)
            {
                Console.WriteLine("Sunday (Воскресенье)");
            }
            else if (x == 1)
            {
                Console.WriteLine("Monday (Понедельник)");
            }
            else if (x == 2)
            {
                Console.WriteLine("Tuesday (Вторник)");
            }
            else if (x == 3)
            {
                Console.WriteLine("Wednesday (Среда)");
            }
            else if (x == 4)
            {
                Console.WriteLine("Thursday (Четверг)");
            }
            else if (x == 1)
            {
                Console.WriteLine("Friday (Пятница)");
            }
            else if (x == 6)
            {
                Console.WriteLine("Saturday (Суботта)");
            }
            else
                Console.WriteLine("Ошибка!");

        }
    }
}