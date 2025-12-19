using System;
namespace begin3
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("сторона прямоугольника a:");
            Console.WriteLine("сторона прямоугольника b:");
            int side_a = Convert.ToInt32(Console.ReadLine());
            int side_b = Convert.ToInt32(Console.ReadLine());
            var perimeter = (side_a + side_b) * 2;
            var area = side_a * side_b;
            Console.WriteLine("Периметр = " + perimeter);
            Console.WriteLine("Площадь = " + area);
        }
    }
}
