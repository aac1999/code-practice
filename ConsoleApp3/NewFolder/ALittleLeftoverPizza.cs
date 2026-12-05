using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3.NewFolder
{
    public class ALittleLeftoverPizza
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());

            int small = 0;
            int medium = 0;
            int large = 0;

            for (int i = 0; i < n; i++)
            {
                string[] input = Console.ReadLine().Split();

                string size = input[0];
                int slices = int.Parse(input[1]);

                if (size == "S")
                    small += slices;
                else if (size == "M")
                    medium += slices;
                else if (size == "L")
                    large += slices;
            }

            int result = (small + 5) / 6
                       + (medium + 7) / 8
                       + (large + 11) / 12;

            Console.WriteLine("Number of Pizza Boxes needed is " + result);
        }
    }
}

