using System;
using CourierService.Models;

namespace CourierService.Services
{
    public class CostCalculator : ICostCalculator
    {
        private readonly double _baseCost;
        private readonly IOfferEngine _offerEngine;

        public CostCalculator(double baseCost, IOfferEngine offerEngine)
        {
            _baseCost = baseCost;
            _offerEngine = offerEngine;
        }

        public void ComputeCost(Package pkg)
        {
            double deliveryCost = _baseCost + (pkg.WeightKg * 10) + (pkg.DistanceKm * 5);
            double percent = _offerEngine.GetDiscountPercent(pkg);
            double discount = Math.Round(deliveryCost * percent / 100.0, 2);
            pkg.Discount = discount;
            pkg.TotalCost = Math.Round(deliveryCost - discount, 2);
        }
    }
}
