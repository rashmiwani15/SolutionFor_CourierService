using System.Collections.Generic;
using CourierService.Models;

namespace CourierService.Services
{
    public class OfferEngine : IOfferEngine
    {
        private readonly List<Offer> _offers;

        public OfferEngine(IEnumerable<Offer> offers)
        {
            _offers = new List<Offer>(offers);
        }

        public static OfferEngine Default() => new OfferEngine(new[]
        {
            new Offer("OFR001", 10, 70, 200, 0, 200),
            new Offer("OFR002", 7, 100, 250, 50, 150),
            new Offer("OFR003", 5, 10, 150, 50, 250)
        });

        public double GetDiscountPercent(Package pkg)
        {
            foreach (var offer in _offers)
            {
                if (pkg.OfferCode == offer.Code &&
                    pkg.WeightKg >= offer.MinWeight && pkg.WeightKg <= offer.MaxWeight &&
                    pkg.DistanceKm >= offer.MinDistance && pkg.DistanceKm <= offer.MaxDistance)
                {
                    return offer.DiscountPercent;
                }
            }
            return 0;
        }
    }
}
