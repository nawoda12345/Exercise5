using System.Collections.Generic;

public class Cart
{
    public List<CartItem> Items { get; } = new();

    public void AddItem(string sku, int quantity, decimal unitPrice)
    {
        Items.Add(new CartItem(sku, quantity, unitPrice));
    }

    public decimal Subtotal => Items.Sum(item => item.LineTotal);
}
