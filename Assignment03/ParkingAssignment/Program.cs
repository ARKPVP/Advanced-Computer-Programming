using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int choice;
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
                string? input = Console.ReadLine();
                if (input == null)
                    return;

                if (!int.TryParse(input, out choice))
                    choice = -1;

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("Goodbye.");
                        break;

                    case 1:
                        // Each batch starts with its own counts and revenue.
                        int motorcycles = 0;
                        int cars = 0;
                        decimal revenue = 0m;

                        Console.Write("Vehicle count: ");
                        input = Console.ReadLine();
                        int count;
                        while (!int.TryParse(input, out count)
                            || count < 1 || count > 20)
                        {
                            if (input == null)
                                return;
                            Console.WriteLine("Invalid input.");
                            Console.Write("Vehicle count: ");
                            input = Console.ReadLine();
                        }

                        for (int i = 1; i <= count; i++)
                        {
                            string prompt = $"Vehicle {i} type (1/2): ";
                            Console.Write(prompt);
                            input = Console.ReadLine();
                            int type;
                            while (!int.TryParse(input, out type)
                                || (type != 1 && type != 2))
                            {
                                if (input == null)
                                    return;
                                Console.WriteLine("Invalid input.");
                                Console.Write(prompt);
                                input = Console.ReadLine();
                            }

                            Console.Write("Hours: ");
                            input = Console.ReadLine();
                            int hours;
                            while (!int.TryParse(input, out hours)
                                || hours < 1 || hours > 24)
                            {
                                if (input == null)
                                    return;
                                Console.WriteLine("Invalid input.");
                                Console.Write("Hours: ");
                                input = Console.ReadLine();
                            }

                            decimal rate;
                            switch (type)
                            {
                                case 1:
                                    rate = MotorcycleRate;
                                    break;
                                case 2:
                                    rate = CarRate;
                                    break;
                                default:
                                    return;
                            }

                            decimal discountRate;
                            if (hours <= 4)
                                discountRate = 0m;
                            else if (hours <= 9)
                                discountRate = MediumDiscount;
                            else
                                discountRate = HighDiscount;

                            decimal gross = hours * rate;
                            decimal fee = gross - gross * discountRate;
                            revenue += fee;
                            if (type == 1)
                                motorcycles++;
                            else
                                cars++;

                            Console.WriteLine($"Fee: {fee:N2} Baht");
                        }

                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {count}");
                        Console.WriteLine($"Motorcycles: {motorcycles}");
                        Console.WriteLine($"Cars: {cars}");
                        Console.WriteLine($"Total revenue: {revenue:N2} Baht");
                        break;

                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }
            } while (choice != 0);
        }
    }
}
