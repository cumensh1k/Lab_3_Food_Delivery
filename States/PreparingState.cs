using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.States;

public sealed class PreparingState : IOrderState
{
    public string Name => "Preparing";

    public void Handle(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.ChangeState(new DeliveringState());
    }
}
