using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Factories;

public sealed class OrderFactory : IOrderFactory
{
    public Order Create(OrderType orderType, bool isExpress = false)
    {
        return orderType switch
        {
            OrderType.Standard => new StandardOrder(),
            OrderType.Special => new SpecialOrder(isExpress),
            _ => throw new ArgumentOutOfRangeException(nameof(orderType), orderType, "Неподдерживаемый тип заказа.")
        };
    }
}
