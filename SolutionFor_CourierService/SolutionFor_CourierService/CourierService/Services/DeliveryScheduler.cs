using System;
using System.Collections.Generic;
using System.Linq;
using CourierService.Entities;
using CourierService.Models;

namespace CourierService.Services
{
    public class DeliveryScheduler : IDeliveryScheduler
    {
        public void Schedule(List<Package> packages, int vehicleCount, double speedKmph, double capacityKg)
        {
            var remaining = packages.ToList();
            var vehicles = new List<Vehicle>();
            for (int i = 0; i < vehicleCount; i++)
                vehicles.Add(new Vehicle(capacityKg, speedKmph));

            while (remaining.Count > 0)
            {
                var vehicle = vehicles.OrderBy(v => v.AvailableAtHours).First();
                var shipment = SelectShipment(remaining, (int)Math.Floor(vehicle.CapacityKg));

                if (shipment.Count == 0)
                    break;

                double maxDistance = shipment.Max(p => p.DistanceKm);
                double oneWayHours = maxDistance / vehicle.SpeedKmph;

                foreach (var pkg in shipment)
                    pkg.DeliveryTimeHours = Math.Round(vehicle.AvailableAtHours + oneWayHours, 2);

                vehicle.AvailableAtHours = Math.Round(vehicle.AvailableAtHours + 2 * oneWayHours, 2);
                foreach (var pkg in shipment)
                    remaining.Remove(pkg);
            }
        }

        internal List<Package> SelectShipment(List<Package> pool, int capacityKg)
        {
            int n = pool.Count;
            var dpCount = new int[capacityKg + 1];
            var dpWeight = new int[capacityKg + 1];
            var dpChoice = new int[capacityKg + 1, n];

            for (int i = 0; i < n; i++)
            {
                int w = (int)Math.Floor(pool[i].WeightKg);
                if (w > capacityKg) continue;
                for (int cap = capacityKg; cap >= w; cap--)
                {
                    int candCount = dpCount[cap - w] + 1;
                    int candWeight = dpWeight[cap - w] + w;

                    bool better = candCount > dpCount[cap] ||
                                  (candCount == dpCount[cap] && candWeight > dpWeight[cap]);

                    if (better)
                    {
                        dpCount[cap] = candCount;
                        dpWeight[cap] = candWeight;
                        for (int k = 0; k < n; k++)
                            dpChoice[cap, k] = dpChoice[cap - w, k];
                        dpChoice[cap, i] = 1;
                    }
                }
            }

            int bestCap = 0;
            for (int cap = 1; cap <= capacityKg; cap++)
            {
                if (dpCount[cap] > dpCount[bestCap] ||
                    (dpCount[cap] == dpCount[bestCap] && dpWeight[cap] > dpWeight[bestCap]))
                {
                    bestCap = cap;
                }
            }

            var selected = new List<Package>();
            if (dpCount[bestCap] == 0)
            {
                var single = pool.Where(p => p.WeightKg <= capacityKg)
                                 .OrderByDescending(p => p.WeightKg)
                                 .ThenBy(p => p.DistanceKm)
                                 .FirstOrDefault();
                if (single != null) selected.Add(single);
                return selected;
            }

            for (int i = 0; i < n; i++)
                if (dpChoice[bestCap, i] == 1) selected.Add(pool[i]);

            selected = selected
                .OrderByDescending(p => p.WeightKg)
                .ThenBy(p => p.DistanceKm)
                .ToList();

            return selected;
        }
    }
}
