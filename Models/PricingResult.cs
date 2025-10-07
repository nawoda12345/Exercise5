using System.Collections.Generic;

public class PricingResult
{
    public decimal Subtotal { get; init; }
    public decimal Discount { get; init; }
    public decimal Total => Subtotal - Discount;
    public List<string> AppliedRules { get; init; } = new();

    public void Print()
    {
        Console.WriteLine($"Subtotal: {Subtotal:C2}, Discount: {Discount:C2}, Total: {Total:C2}");
        foreach (var rule in AppliedRules)
        {
            Console.WriteLine($"  - {rule}");
        }
    }
}
