using System;
using System.Collections.Generic;

public class TieredBulkDiscountStrategy : IPricingStrategy
{
    private readonly Dictionary<int, decimal> _tiers;

    public TieredBulkDiscountStrategy(Dictionary<int, decimal> tiers)
    {
        _tiers = tiers ?? throw new ArgumentNullException(nameof(tiers));
    }

    public PricingResult CalculateTotal(Cart cart)
    {
        var subtotal = cart.Subtotal;
        decimal discount = 0;
        var rules = new List<string>();

        foreach (var item in cart.Items)
        {
            var applicableTier = GetBestTier(item.Quantity);
            if (applicableTier > 0)
            {
                var itemDiscount = item.LineTotal * applicableTier;
                discount += itemDiscount;
                rules.Add($"Tiered bulk on {item.Sku}: qty={item.Quantity}, tier={applicableTier * 100:F0} %");
            }
        }

        return new PricingResult
        {
            Subtotal = subtotal,
            Discount = Math.Round(discount, 2),
            AppliedRules = rules.Count > 0 ? rules : new List<string> { "No tiered bulk discounts applied" }
        };
    }

    private decimal GetBestTier(int quantity)
    {
        decimal bestDiscount = 0m;
        foreach (var kvp in _tiers)
        {
            if (quantity >= kvp.Key && kvp.Value > bestDiscount)
            {
                bestDiscount = kvp.Value;
            }
        }
        return bestDiscount;
    }
}
