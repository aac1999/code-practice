using System;

namespace ConsoleApp3.NewFolder;

class aMultiplicationGame
{
    static void Main()
    {
        for (int i = 0; i < 30; i++) //while ((line = Console.ReadLine()) != null)
        {
            string line = Console.ReadLine();

            if (line == null)
                break;

            long n = long.Parse(line);

            long limit = 1;
            bool stanTurn = true;

            while (limit < n)
            {
                if (stanTurn)
                    limit *= 9;
                else
                    limit *= 2;

                stanTurn = !stanTurn;
            }

            Console.WriteLine(stanTurn ? "Ollie wins." : "Stan wins.");
        }
    }
}
