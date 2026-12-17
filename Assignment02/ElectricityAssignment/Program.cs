using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            Console.Write("Customer name: ");
            string? customer = Console.ReadLine();
            Console.Write("Previous meter: ");
            string? previousText = Console.ReadLine();
            Console.Write("Current meter: ");
            string? currentText = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(customer)
                || !int.TryParse(previousText, out int previous)
                || !int.TryParse(currentText, out int current)
                || previous < 0 || current < previous)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // Apply one rate to all units used this month.
            int units = current - previous;
            decimal rate;
            if (units <= 150)
                rate = LowRate;
            else if (units <= 400)
                rate = MediumRate;
            else
                rate = HighRate;

            decimal electricity = units * rate;
            decimal subtotal = electricity + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal payment = subtotal + vat;

            Console.WriteLine();
            Console.WriteLine("=== Electricity Bill ===");
            Console.WriteLine($"Customer       : {customer}");
            Console.WriteLine($"Units used     : {units}");
            Console.WriteLine($"Rate per unit  : {rate:N2}");
            Console.WriteLine($"Electricity    : {electricity:N2}");
            Console.WriteLine($"Service fee    : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal       : {subtotal:N2}");
            Console.WriteLine($"VAT            : {vat:N2}");
            Console.WriteLine($"Total payment  : {payment:N2} Baht");
        }
    }
}
