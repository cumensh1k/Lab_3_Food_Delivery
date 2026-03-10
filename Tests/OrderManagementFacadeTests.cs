using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Facade;
using FoodDeliveryLab3.Factories;
using FoodDeliveryLab3.Models;
using FoodDeliveryLab3.Observers;
using FoodDeliveryLab3.States;

namespace FoodDeliveryLab3.Tests;

public sealed class OrderManagementFacadeTests
{
    [Fact]
    public void CreateOrder_FromMenu_CreatesOrderAndCalculatesTotal()
    {
        var menu = TestData.CreateMenu();
        var facade = new OrderManagementFacade(menu, new OrderFactory(), TestData.CreatePriceCalculator());

        var orderId = facade.CreateOrder(
            OrderType.Special,
            true,
            new[]
            {
                (Guid.Parse("11111111-1111-1111-1111-111111111111"), 1),
                (Guid.Parse("33333333-3333-3333-3333-333333333333"), 2)
            },
            new[] { "Напитки без сахара" });

        var total = facade.CalculateTotal(orderId);
        var order = facade.GetOrder(orderId);

        Assert.Equal(911.5m, total);
        var specialOrder = Assert.IsType<SpecialOrder>(order);
        Assert.Contains("Напитки без сахара", specialOrder.Preferences);
    }

    [Fact]
    public void AdvanceStatus_ChangesStateInsideFacade()
    {
        var menu = TestData.CreateMenu();
        var facade = new OrderManagementFacade(menu, new OrderFactory(), TestData.CreatePriceCalculator());

        var orderId = facade.CreateOrder(
            OrderType.Standard,
            false,
            new[]
            {
                (Guid.Parse("22222222-2222-2222-2222-222222222222"), 1)
            });

        facade.AdvanceStatus(orderId);

        Assert.Equal("Delivering", facade.GetStatus(orderId));
        Assert.IsType<DeliveringState>(facade.GetOrder(orderId).State);
    }

    [Fact]
    public void SubscribeToOrder_ObserverReceivesNotification()
    {
        var menu = TestData.CreateMenu();
        var facade = new OrderManagementFacade(menu, new OrderFactory(), TestData.CreatePriceCalculator());
        var observer = new OrderStatusLogObserver();

        var orderId = facade.CreateOrder(
            OrderType.Standard,
            false,
            new[]
            {
                (Guid.Parse("22222222-2222-2222-2222-222222222222"), 1)
            });

        facade.SubscribeToOrder(orderId, observer);
        facade.AdvanceStatus(orderId);

        Assert.Single(observer.Logs);
    }

    [Fact]
    public void CreateOrder_WithUnknownMenuItem_ThrowsException()
    {
        var menu = TestData.CreateMenu();
        var facade = new OrderManagementFacade(menu, new OrderFactory(), TestData.CreatePriceCalculator());

        Assert.Throws<KeyNotFoundException>(() => facade.CreateOrder(
            OrderType.Standard,
            false,
            new[]
            {
                (Guid.NewGuid(), 1)
            }));
    }
}
