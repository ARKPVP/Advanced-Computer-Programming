using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Purchase amount: ");
            decimal amount = decimal.Parse(Console.ReadLine()!);
            Console.Write("Member (Y/N): ");
            bool isMember = Console.ReadLine() == "Y";

            if (amount >= 0)
            {
                decimal discount = 0m;
                if ((isMember && amount >= 1000m) || amount >= 2000m)
                {
                    discount = amount * 0.10m;
                }

                Console.WriteLine(FormattableString.Invariant($"Discount: {discount:F2}"));
                Console.WriteLine(FormattableString.Invariant($"Net: {amount - discount:F2}"));
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }
    }
}
