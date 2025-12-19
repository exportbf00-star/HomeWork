using System;
namespace begin9
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("первое число:");
            Console.WriteLine("второе число");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            var a1 = Math.Pow(a, 2);
            var b1 = Math.Pow(b, 2);
            var w = a1 + b1;
            var x = a1 - b1;
            var y = a1 * b1;
            var z = a1 / b1;
            Console.WriteLine("сумма = " + w + "\n разность = " + x + "\n произведение = " + y + "\n частное = " + z);

        }
    }
    }
