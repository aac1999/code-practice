using System;

namespace ConsoleApp3.NewFolder;

class aleidibio
{
    static void Main()
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());

        if (a < 1 || a > 100 || b < 1 || b > 100 || c < 720 || c > 1439)
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        Console.WriteLine(c - a - b);
    }
}