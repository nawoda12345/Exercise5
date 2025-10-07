using System;

class Program
{
    static void Main()
    {
        var cart = new Cart();
        cart.AddItem("SKU-APPLE", 3, 1.25m);
        cart.AddItem("SKU-BANANA", 6, 0.80m);
        cart.AddItem("SKU-CHOC", 2, 2.50m);

        PrintCart(cart);

        RunScenario("== Standard ==", "standard", cart);
        RunScenario("== 15% off all items ==", "percentage:15", cart);
        RunScenario("== 10% off CHOC only ==", "percentage:10:SKU-CHOC", cart);
        RunScenario("== Buy2Get1 on BANANA ==", "bxgy:SKU-BANANA:2:1", cart);
        RunScenario("== Tiered bulk (5@5%, 10@12%) ==", "tiered:5@0.05|10@0.12", cart);
    }

    static void RunScenario(string title, string config, Cart cart)
    {
        Console.WriteLine($"\n{title}");

        var strategy = PricingStrategyFactory.Create(config);
        var calculator = new PriceCalculator(strategy);
        var result = calculator.Calculate(cart);

        result.Print();
    }

    static void PrintCart(Cart cart)
    {
        Console.WriteLine("Cart Items:");
        foreach (var item in cart.Items)
        {
            Console.WriteLine($"  Sku: {item.Sku} | Quantity: x{item.Quantity} | UnitPrice: {item.UnitPrice:C2}");
        }
    }
}
