using FoodDeliveryLab3.Models;
using FoodDeliveryLab3.Observers;

namespace FoodDeliveryLab3.Tests;

public sealed class ObserverTests
{
    [Fact]
    public void Observer_IsNotified_WhenOrderStateChanges()
    {
        var order = new StandardOrder();
        var observer = new OrderStatusLogObserver();

        order.Subscribe(observer);
        order.AdvanceState();

        Assert.Single(observer.Logs);
        Assert.Contains("Preparing -> Delivering", observer.Logs[0]);
    }
}
