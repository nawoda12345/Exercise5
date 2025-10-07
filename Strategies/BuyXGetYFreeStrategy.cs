using System;
using System.Collections.Generic;

public class BuyXGetYFreeStrategy : IPricingStrategy
{
    private readonly string _sku;
    private readonly int _buyQty;
    private readonly int _freeQty;

    public BuyXGetYFreeStrategy(string sku, int buyQty, int freeQty)
    {
        _sku = sku;
        _buyQty = buyQty;
        _freeQty = freeQty;

        if (_buyQty <= 0 || _freeQty <= 0)
            throw new ArgumentException("Buy and Free quantities must be greater than 0.");
    }

    public PricingResult CalculateTotal(Cart cart)
    {
        var subtotal = cart.Subtotal;
        decimal discount = 0;
        int freeItems = 0;

        foreach (var item in cart.Items)
        {
            if (item.Sku == _sku)
            {
                var groupSize = _buyQty + _freeQty;
                var sets = item.Quantity / groupSize;
                freeItems = sets * _freeQty;
                discount = freeItems * item.UnitPrice;
                break;
            }
        }

        return new PricingResult
        {
            Subtotal = subtotal,
            Discount = Math.Round(discount, 2),
            AppliedRules = new List<string>
            {
                $"Buy {_buyQty} Get {_freeQty} Free on {_sku}: free units={freeItems}"
            }
        };
    }
}
