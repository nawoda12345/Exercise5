public interface IPricingStrategy
{
    PricingResult CalculateTotal(Cart cart);
}
