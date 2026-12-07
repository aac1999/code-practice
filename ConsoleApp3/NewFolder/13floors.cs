using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3.NewFolder;
class _13floors
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        if (n < 1 || n > 1000000)
        {
            Console.WriteLine("Number must be between 1 and 1 000 000.");
            return;
        }

        if (n >= 13)
            n++;

        Console.WriteLine(n);
    }
}
