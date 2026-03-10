using FoodDeliveryLab3.Models;
using FoodDeliveryLab3.Pricing;

namespace FoodDeliveryLab3.Tests;

public sealed class PriceCalculatorTests
{
    [Fact]
    public void BasePriceCalculator_ReturnsSumOfOrderItems()
    {
        var pizza = new MenuItem(Guid.NewGuid(), "Пицца", 500m);
        var cola = new MenuItem(Guid.NewGuid(), "Кола", 100m);
        var order = new StandardOrder();
        order.AddItem(new OrderItem(pizza, 2));
        order.AddItem(new OrderItem(cola, 1));

        var calculator = new BasePriceCalculator();

        var total = calculator.Calculate(order);

        Assert.Equal(1100m, total);
    }

    [Fact]
    public void DecoratedCalculator_ForStandardOrder_ReturnsExpectedTotal()
    {
        var pizza = new MenuItem(Guid.NewGuid(), "Пицца", 500m);
        var cola = new MenuItem(Guid.NewGuid(), "Кола", 100m);
        var order = new StandardOrder();
        order.AddItem(new OrderItem(pizza, 2));
        order.AddItem(new OrderItem(cola, 1));

        IPriceCalculator calculator = TestData.CreatePriceCalculator();

        var total = calculator.Calculate(order);

        Assert.Equal(1139.5m, total);
    }

    [Fact]
    public void DecoratedCalculator_ForExpressOrder_ReturnsExpectedTotal()
    {
        var pizza = new MenuItem(Guid.NewGuid(), "Пицца", 500m);
        var order = new SpecialOrder(true);
        order.AddItem(new OrderItem(pizza, 1));

        IPriceCalculator calculator = TestData.CreatePriceCalculator();

        var total = calculator.Calculate(order);

        Assert.Equal(722.5m, total);
    }
}
