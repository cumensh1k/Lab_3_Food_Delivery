using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.States;

public interface IOrderState
{
    string Name { get; }
    void Handle(Order order);
}
