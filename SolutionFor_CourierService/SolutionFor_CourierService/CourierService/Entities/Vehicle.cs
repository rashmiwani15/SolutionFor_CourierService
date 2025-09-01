namespace CourierService.Entities
{
    public class Vehicle
    {
        public double CapacityKg { get; }
        public double SpeedKmph { get; }
        public double AvailableAtHours { get; set; }

        public Vehicle(double capacityKg, double speedKmph)
        {
            CapacityKg = capacityKg;
            SpeedKmph = speedKmph;
            AvailableAtHours = 0;
        }
    }
}
