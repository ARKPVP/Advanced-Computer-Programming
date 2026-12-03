using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("1. Add  2. Subtract");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();

            if (choice == "1" || choice == "2")
            {
                Console.Write("First number: ");
                int first = int.Parse(Console.ReadLine()!);
                Console.Write("Second number: ");
                int second = int.Parse(Console.ReadLine()!);

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Result: {first + second}");
                        break;
                    case "2":
                        Console.WriteLine($"Result: {first - second}");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }
    }
}
