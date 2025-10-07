using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

public static class PricingStrategyFactory
{
    public static IPricingStrategy Create(string config)
    {
        // Examples:
        // "standard"
        // "percentage:10"
        // "percentage:10:SKU1,SKU2"
        // "bxgy:SKU-BANANA:2:1"
        // "tiered:5@0.05|10@0.12"

        var parts = config.Split(':', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            throw new ArgumentException("Invalid config string.");

        var type = parts[0].ToLowerInvariant();

        switch (type)
        {
            case "standard":
                return new StandardPricing();

            case "percentage":
                {
                    var args = parts[1].Split(':');
                    var percent = decimal.Parse(args[0], CultureInfo.InvariantCulture);

                    if (args.Length > 1)
                    {
                        var skus = args[1].Split(',').Select(s => s.Trim());
                        return new PercentageDiscountStrategy(percent, skus);
                    }

                    return new PercentageDiscountStrategy(percent);
                }

            case "bxgy":
                {
                    var args = parts[1].Split(':');
                    if (args.Length != 3)
                        throw new ArgumentException("Invalid bxgy format. Expected: bxgy:SKU:buyQty:freeQty");

                    var sku = args[0];
                    var buy = int.Parse(args[1]);
                    var free = int.Parse(args[2]);

                    return new BuyXGetYFreeStrategy(sku, buy, free);
                }

            case "tiered":
                {
                    var rawTiers = parts[1].Split('|');
                    var tiers = new Dictionary<int, decimal>();

                    foreach (var tier in rawTiers)
                    {
                        var t = tier.Split('@');
                        var qty = int.Parse(t[0]);
                        var discount = decimal.Parse(t[1], CultureInfo.InvariantCulture);

                        tiers[qty] = discount;
                    }

                    return new TieredBulkDiscountStrategy(tiers);
                }

            default:
                throw new NotSupportedException($"Strategy '{type}' is not supported.");
        }
    }
}
