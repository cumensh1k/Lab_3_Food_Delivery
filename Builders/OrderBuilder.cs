using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Factories;
using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Builders;

public sealed class OrderBuilder
{
    private readonly Order _order;

    public OrderBuilder(IOrderFactory factory, OrderType orderType, bool isExpress = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _order = factory.Create(orderType, isExpress);
    }

    public OrderBuilder AddMenuItem(MenuItem menuItem, int quantity)
    {
        _order.AddItem(new OrderItem(menuItem, quantity));
        return this;
    }

    public OrderBuilder AddPreference(string preference)
    {
        if (_order is not SpecialOrder specialOrder)
        {
            throw new InvalidOperationException("Пожелания могут быть добавлены только для специального заказа.");
        }

        specialOrder.AddPreference(preference);
        return this;
    }

    public Order Build()
    {
        if (_order.Items.Count == 0)
        {
            throw new InvalidOperationException("Заказ обязан содержать хотя бы одну позицию из меню.");
        }

        return _order;
    }
}
