using FoodDeliveryLab3.Builders;
using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Factories;
using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Tests;

public sealed class OrderBuilderTests
{
    [Fact]
    public void Build_WithItems_ReturnsOrder()
    {
        var factory = new OrderFactory();
        var pizza = new MenuItem(Guid.NewGuid(), "Пицца", 500m);

        var order = new OrderBuilder(factory, OrderType.Standard)
            .AddMenuItem(pizza, 2)
            .Build();

        Assert.Single(order.Items);
    }

    [Fact]
    public void Build_WithoutItems_ThrowsException()
    {
        var factory = new OrderFactory();

        var builder = new OrderBuilder(factory, OrderType.Standard);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void AddPreference_ForSpecialOrder_AddsPreference()
    {
        var factory = new OrderFactory();
        var pizza = new MenuItem(Guid.NewGuid(), "Пицца", 500m);

        var order = new OrderBuilder(factory, OrderType.Special, true)
            .AddMenuItem(pizza, 1)
            .AddPreference("Без огурцов")
            .Build();

        var specialOrder = Assert.IsType<SpecialOrder>(order);
        Assert.Contains("Без огурцов", specialOrder.Preferences);
    }

    [Fact]
    public void AddPreference_ForStandardOrder_ThrowsException()
    {
        var factory = new OrderFactory();
        var builder = new OrderBuilder(factory, OrderType.Standard);

        Assert.Throws<InvalidOperationException>(() => builder.AddPreference("Без огурцов"));
    }
}
