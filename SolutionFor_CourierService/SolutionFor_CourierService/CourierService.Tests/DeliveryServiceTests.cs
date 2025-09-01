using System.Collections.Generic;
using CourierService.Models;
using CourierService.Services;
using FluentAssertions;
using Xunit;

namespace CourierService.Tests
{
    public class DeliveryServiceTests
    {
        [Fact]
        public void CostCalculator_Applies_Offer_When_Valid()
        {
            var calc = new CostCalculator(100, OfferEngine.Default());
            var package = new Package("PKG3", 10, 100, "OFR003");

            calc.ComputeCost(package);

            package.Discount.Should().Be(35);
            package.TotalCost.Should().Be(665);
        }

        [Fact]
        public void CostCalculator_No_Discount_When_Invalid()
        {
            var calc = new CostCalculator(100, OfferEngine.Default());
            var pkg = new Package("PKG1", 5, 5, "OFR001");

            calc.ComputeCost(pkg);

            pkg.Discount.Should().Be(0);
            pkg.TotalCost.Should().Be(175);
        }

        [Fact]
        public void Scheduler_Maximizes_Count_Then_Weight()
        {
            var pkgs = new List<Package>
            {
                new Package("A", 90, 10, "NA"),
                new Package("B", 90, 10, "NA"),
                new Package("C", 20, 10, "NA"),
                new Package("D", 20, 10, "NA"),
            };

            IDeliveryScheduler scheduler = new DeliveryScheduler();
            scheduler.Schedule(pkgs, vehicleCount: 1, speedKmph: 100, capacityKg: 100);

            double earliest = double.MaxValue;
            foreach (var p in pkgs) if (p.DeliveryTimeHours < earliest) earliest = p.DeliveryTimeHours;
            int earliestCount = 0;
            foreach (var p in pkgs) if (p.DeliveryTimeHours == earliest) earliestCount++;

            earliestCount.Should().Be(2);
        }
    }
}
