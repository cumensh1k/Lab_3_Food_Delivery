using FoodDeliveryLab3.Models;
using FoodDeliveryLab3.Pricing;
using DeliveryMenu = FoodDeliveryLab3.Menu.Menu;

namespace FoodDeliveryLab3.Tests;

public static class TestData
{
    public static DeliveryMenu CreateMenu()
    {
        var menu = new DeliveryMenu();
        menu.AddItem(new MenuItem(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Пицца", 500m));
        menu.AddItem(new MenuItem(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Бургер", 300m));
        menu.AddItem(new MenuItem(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Кола", 100m));
        return menu;
    }

    public static IPriceCalculator CreatePriceCalculator()
    {
        return new DeliveryFeeDecorator(
            new TaxDecorator(
                new DiscountDecorator(
                    new BasePriceCalculator(),
                    0.10m),
                0.05m),
            100m,
            250m);
    }
}
