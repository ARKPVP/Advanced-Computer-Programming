using System;
using System.Globalization;

namespace ShippingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal MemberDiscount = 0.10m;
            const decimal DistanceRate = 0.50m;
            const decimal ExpressFee = 50m;
            const decimal SmallFee = 35m;
            const decimal MediumFee = 60m;
            const decimal LargeFee = 100m;
            const decimal OversizeFee = 150m;

            Console.Write("Sender name: ");
            string? sender = Console.ReadLine();
            Console.Write("Weight (kg): ");
            string? weightText = Console.ReadLine();
            Console.Write("Distance (km): ");
            string? distanceText = Console.ReadLine();
            Console.Write("Service (1=Standard, 2=Express): ");
            string? serviceText = Console.ReadLine();
            Console.Write("Member (Y/N): ");
            string? member = Console.ReadLine()?.Trim().ToUpperInvariant();

            const NumberStyles Number = NumberStyles.AllowDecimalPoint
                | NumberStyles.AllowLeadingSign;
            if (string.IsNullOrWhiteSpace(sender)
                || !decimal.TryParse(weightText?.Trim(), Number, null, out decimal weight)
                || !decimal.TryParse(distanceText?.Trim(), Number, null, out decimal distance)
                || weight <= 0 || distance <= 0
                || !int.TryParse(serviceText, out int service)
                || (service != 1 && service != 2)
                || (member != "Y" && member != "N"))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            decimal baseFee;
            if (weight <= 1m)
                baseFee = SmallFee;
            else if (weight <= 5m)
                baseFee = MediumFee;
            else if (weight <= 10m)
                baseFee = LargeFee;
            else
                baseFee = OversizeFee;

            decimal distanceFee = distance * DistanceRate;
            decimal extraFee = service == 2 ? ExpressFee : 0m;
            string serviceName = service == 2 ? "Express" : "Standard";
            decimal total = baseFee + distanceFee + extraFee;
            decimal discount = member == "Y" ? total * MemberDiscount : 0m;
            decimal subtotal = total - discount;
            decimal vat = subtotal * VatRate;
            decimal netAmount = subtotal + vat;

            Console.WriteLine();
            Console.WriteLine("=== Shipping Summary ===");
            Console.WriteLine($"Sender         : {sender}");
            Console.WriteLine($"Service        : {serviceName}");
            Console.WriteLine($"Weight         : {weight:N2} kg");
            Console.WriteLine($"Base fee       : {baseFee:N2}");
            Console.WriteLine($"Distance fee   : {distanceFee:N2}");
            Console.WriteLine($"Extra fee      : {extraFee:N2}");
            Console.WriteLine($"Total          : {total:N2}");
            Console.WriteLine($"Discount       : {discount:N2}");
            Console.WriteLine($"VAT            : {vat:N2}");
            Console.WriteLine($"Net amount     : {netAmount:N2} Baht");
        }
    }
}
