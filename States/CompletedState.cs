using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.States;

public sealed class CompletedState : IOrderState
{
    public string Name => "Completed";

    public void Handle(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        throw new InvalidOperationException("Заказ в статусе Completed не может поменять состояние.");
    }
}
