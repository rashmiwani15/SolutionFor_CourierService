namespace CourierService.Models
{
    public record Offer(string Code, double DiscountPercent, double MinWeight, double MaxWeight, double MinDistance, double MaxDistance);
}
