using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Pricing;

public interface IPriceCalculator
{
    decimal Calculate(Order order);
}
