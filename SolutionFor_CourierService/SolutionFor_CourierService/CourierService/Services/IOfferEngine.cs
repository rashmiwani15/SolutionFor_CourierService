using CourierService.Models;

namespace CourierService.Services
{
    public interface IOfferEngine
    {
        double GetDiscountPercent(Package pkg);
    }
}
