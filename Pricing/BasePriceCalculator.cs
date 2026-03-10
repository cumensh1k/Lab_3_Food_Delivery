using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Pricing;

public sealed class BasePriceCalculator : IPriceCalculator
{
    public decimal Calculate(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.Items.Sum(item => item.GetCost());
    }
}
