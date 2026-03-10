namespace FoodDeliveryLab3.Models;

public sealed class OrderItem
{
    public MenuItem MenuItem { get; }
    public int Quantity { get; }

    public OrderItem(MenuItem menuItem, int quantity)
    {
        MenuItem = menuItem ?? throw new ArgumentNullException(nameof(menuItem));

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Количество позиции в заказе должно быть положительным.");
        }

        Quantity = quantity;
    }

    public decimal GetCost() => MenuItem.Price * Quantity;
}
