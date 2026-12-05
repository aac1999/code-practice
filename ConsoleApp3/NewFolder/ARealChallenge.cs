using System;

namespace ConsoleApp3.NewFolder
{
    public class ARealChallenge
    {
        static void Main()
        {
            double area = double.Parse(Console.ReadLine());

            double side = Math.Sqrt(area);

            double perimeter = 4 * side;

            Console.WriteLine(perimeter);
        }
    }
}
