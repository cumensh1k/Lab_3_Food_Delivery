using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Factories;

public interface IOrderFactory
{
    Order Create(OrderType orderType, bool isExpress = false);
}
