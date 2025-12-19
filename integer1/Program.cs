using System;
namespace integer1
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введите сантиметры:");
            double sentimeter = Convert.ToInt32(Console.ReadLine());
            var metr = sentimeter / 100;
            Console.WriteLine("в метрах = " + metr);
        }
    }
}