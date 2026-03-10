using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.States;

public sealed class DeliveringState : IOrderState
{
    public string Name => "Delivering";

    public void Handle(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.ChangeState(new CompletedState());
    }
}
