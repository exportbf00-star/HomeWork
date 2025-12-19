using System;
namespace begin11
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine(" первое не нулевое число:");
            Console.WriteLine(" второе не нулевое число:");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            var x = Math.Abs(a) + Math.Abs(b);
            var y = Math.Abs(a) - Math.Abs(b);
            var z = Math.Abs(a) * Math.Abs(b);
            var s = Math.Abs(a) / Math.Abs(b);
            Console.WriteLine("сумма:" + x + "\n разность:" + y + "\n произведение:" + z + "\n частное:" + s);

        }
    }
}