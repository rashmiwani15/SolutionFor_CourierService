namespace CourierService.Models
{
    public class Package
    {
        public string Id { get; }
        public double WeightKg { get; }
        public double DistanceKm { get; }
        public string OfferCode { get; }

        public double Discount { get; set; }
        public double TotalCost { get; set; }
        public double DeliveryTimeHours { get; set; }

        public Package(string id, double weightKg, double distanceKm, string offerCode)
        {
            Id = id;
            WeightKg = weightKg;
            DistanceKm = distanceKm;
            OfferCode = offerCode;
        }
    }
}
