public class StandardPricing : IPricingStrategy
{
    public PricingResult CalculateTotal(Cart cart)
    {
        var subtotal = cart.Subtotal;

        return new PricingResult
        {
            Subtotal = subtotal,
            Discount = 0m,
            AppliedRules = new List<string> { "Standard pricing (no discounts)" }
        };
    }
}
