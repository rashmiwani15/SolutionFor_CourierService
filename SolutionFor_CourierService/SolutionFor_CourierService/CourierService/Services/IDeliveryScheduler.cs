using System.Collections.Generic;
using CourierService.Models;

namespace CourierService.Services
{
    public interface IDeliveryScheduler
    {
        void Schedule(List<Package> packages, int vehicleCount, double speedKmph, double capacityKg);
    }
}
