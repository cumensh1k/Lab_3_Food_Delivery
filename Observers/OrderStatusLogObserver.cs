using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Observers;

public sealed class OrderStatusLogObserver : IOrderObserver
{
    private readonly List<string> _logs = new();

    public IReadOnlyList<string> Logs => _logs.AsReadOnly();

    public void OnOrderStateChanged(Order order, string oldState, string newState)
    {
        ArgumentNullException.ThrowIfNull(order);
        _logs.Add($"Order {order.Id}: {oldState} -> {newState}");
    }
}
