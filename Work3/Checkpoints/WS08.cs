using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            const int target = 3;

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Check {i}");
                if (i == target)
                {
                    Console.WriteLine($"Found {i}");
                    break;
                }
            }

            Console.Write("Odd: ");
            for (int i = 1; i <= 5; i++)
            {
                if (i % 2 == 0)
                {
                    continue;
                }

                Console.Write($"{i} ");
            }
            Console.WriteLine();
        }
    }
}
