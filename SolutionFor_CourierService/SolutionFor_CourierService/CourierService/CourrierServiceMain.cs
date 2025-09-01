using System;
using System.Collections.Generic;
using System.Globalization;
using CourierService.Models;
using CourierService.Services;

namespace CourierService
{
    public static class CourrierServiceMain
    {
        public static void Main(string[] args)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            var first = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double baseCost = double.Parse(first[0]);
            int packageCount = int.Parse(first[1]);

            var packages = new List<Package>();
            for (int i = 0; i < packageCount; i++)
            {
                var parts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                packages.Add(new Package(parts[0], double.Parse(parts[1]), double.Parse(parts[2]), parts[3]));
            }

            var vparts = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int vehicles = int.Parse(vparts[0]);
            double speed = double.Parse(vparts[1]);
            double capacity = double.Parse(vparts[2]);

            IOfferEngine offerEngine = OfferEngine.Default();
            ICostCalculator costCalculator = new CostCalculator(baseCost, offerEngine);
            IDeliveryScheduler scheduler = new DeliveryScheduler();

            foreach (var pkg in packages) costCalculator.ComputeCost(pkg);
            scheduler.Schedule(packages, vehicles, speed, capacity);

            foreach (var pkg in packages)
                Console.WriteLine($"{pkg.Id} {pkg.Discount:F0} {pkg.TotalCost:F0} {pkg.DeliveryTimeHours:F2}");
        }
    }
}
