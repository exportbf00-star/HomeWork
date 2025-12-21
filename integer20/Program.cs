using System;
namespace integer20
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("введтие секунды:");
            int timeInSeconds = Convert.ToInt32(Console.ReadLine());
            var hours = timeInSeconds / 3600;
            var minutes = (timeInSeconds % 3600) / 60;
            var seconds = timeInSeconds % 60;
            Console.WriteLine($"общее время = {hours}:{minutes}:{seconds}");
        }
    }
}

