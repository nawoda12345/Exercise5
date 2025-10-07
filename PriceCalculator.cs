public class PriceCalculator
{
    private IPricingStrategy _strategy;

    public PriceCalculator(IPricingStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IPricingStrategy strategy)
    {
        _strategy = strategy;
    }

    public PricingResult Calculate(Cart cart)
    {
        return _strategy.CalculateTotal(cart);
    }
}
