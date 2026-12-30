using ShopBilling.Core;

var items = new List<CartItem>
{
    new CartItem { Name = "Laptop", Price = 800, Quantity = 2 },
    new CartItem { Name = "Mouse", Price = 500, Quantity = 1 }
};

var billing = new BillingService();

decimal subtotal = billing.GetSubtotal(items);
decimal discount = billing.GetDiscount(subtotal, "SAVE10");
decimal total = billing.GetTotal(subtotal, discount);

Console.WriteLine($"Subtotal: {subtotal}");
Console.WriteLine($"Discount: {discount}");
Console.WriteLine($"Total: {total}");