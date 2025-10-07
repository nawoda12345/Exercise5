public class CartItem
{
    public string Sku { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public CartItem(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public decimal LineTotal => Quantity * UnitPrice;
}
