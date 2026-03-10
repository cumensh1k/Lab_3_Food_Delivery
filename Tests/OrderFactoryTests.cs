using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Factories;
using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Tests;

public sealed class OrderFactoryTests
{
    [Fact]
    public void Create_WithStandardType_ReturnsStandardOrder()
    {
        var factory = new OrderFactory();

        var order = factory.Create(OrderType.Standard);

        Assert.IsType<StandardOrder>(order);
    }

    [Fact]
    public void Create_WithSpecialType_ReturnsSpecialOrder()
    {
        var factory = new OrderFactory();

        var order = factory.Create(OrderType.Special, true);

        var specialOrder = Assert.IsType<SpecialOrder>(order);
        Assert.True(specialOrder.IsExpress);
    }
}
