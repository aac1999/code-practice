
using System;
using System.Linq;

namespace ConsoleApp3.NewFolder;
class abc
{
    static void Main()
    {
        int[] numbers = Console.ReadLine()
            .Split()
            .Select(int.Parse)
            .OrderBy(x => x)
            .ToArray();

        //Array.Sort(numbers);

        string order = Console.ReadLine();

        foreach (char c in order)
        {
            if (c == 'A')
                Console.Write(numbers[0] + " ");
            else if (c == 'B')
                Console.Write(numbers[1] + " ");
            else
                Console.Write(numbers[2] + " ");
        }
    }
}
