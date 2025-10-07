using System;
using System.Collections.Generic;
using System.Linq;

public class PercentageDiscountStrategy : IPricingStrategy
{
    private readonly decimal _percentage;
    private readonly HashSet<string>? _eligibleSkus;

    public PercentageDiscountStrategy(decimal percentage, IEnumerable<string>? skus = null)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 100.");

        _percentage = percentage / 100;
        _eligibleSkus = skus != null ? new HashSet<string>(skus) : null;
    }

    public PricingResult CalculateTotal(Cart cart)
    {
        var subtotal = cart.Subtotal;
        decimal discount = 0;

        foreach (var item in cart.Items)
        {
            if (_eligibleSkus == null || _eligibleSkus.Contains(item.Sku))
            {
                discount += item.LineTotal * _percentage;
            }
        }

        return new PricingResult
        {
            Subtotal = subtotal,
            Discount = Math.Round(discount, 2),
            AppliedRules = new List<string>
            {
                _eligibleSkus == null
                    ? $"Percentage discount: {_percentage * 100:F0} % on all items"
                    : $"Percentage discount: {_percentage * 100:F0} % on SKUs: {string.Join(", ", _eligibleSkus)}"
            }
        };
    }
}
