
using System;

namespace ConsoleApp3.NewFolder;
class _99problems
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        if (n < 1 || n > 10000)
        {
            Console.WriteLine("Number must be between 1 and 10000.");
            return;
        }

        if (n % 100 == 99)
        {
            Console.WriteLine("Number cannot end in 99.");
            return;
        }

        int lower = (n / 100) * 100 - 1;
        int upper = lower + 100;

        if (lower <= 0)
            Console.WriteLine(upper);
        else if (n - lower < upper - n)
            Console.WriteLine(lower);
        else
            Console.WriteLine(upper);
    }
}
