
using System;

namespace ConsoleApp3.NewFolder
{
    public class FizzBuzz
    {
        static void Main()
        {
            string[] input = Console.ReadLine().Split();

            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);
            int n = int.Parse(input[2]);

            if (b <= a)
            {
                Console.WriteLine("b must be larger than a");
                return;
            }

            for (int i = 1; i <= n; i++)
            {
                if (i % a == 0 && i % b == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % a == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % b == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
