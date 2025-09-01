using CourierService.Models;

namespace CourierService.Services
{
    public interface ICostCalculator
    {
        void ComputeCost(Package pkg);
    }
}
