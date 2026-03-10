using FoodDeliveryLab3.Builders;
using FoodDeliveryLab3.Enums;
using FoodDeliveryLab3.Factories;
using FoodDeliveryLab3.Models;
using FoodDeliveryLab3.Observers;
using FoodDeliveryLab3.Pricing;
using DeliveryMenu = FoodDeliveryLab3.Menu.Menu;

namespace FoodDeliveryLab3.Facade;

public sealed class OrderManagementFacade
{
    private readonly DeliveryMenu _menu;
    private readonly IOrderFactory _orderFactory;
    private readonly IPriceCalculator _priceCalculator;
    private readonly Dictionary<Guid, Order> _orders = new();

    public OrderManagementFacade(DeliveryMenu menu, IOrderFactory orderFactory, IPriceCalculator priceCalculator)
    {
        _menu = menu ?? throw new ArgumentNullException(nameof(menu));
        _orderFactory = orderFactory ?? throw new ArgumentNullException(nameof(orderFactory));
        _priceCalculator = priceCalculator ?? throw new ArgumentNullException(nameof(priceCalculator));
    }

    public Guid CreateOrder(
        OrderType orderType,
        bool isExpress,
        IEnumerable<(Guid MenuItemId, int Quantity)> items,
        IEnumerable<string>? preferences = null)
    {
        ArgumentNullException.ThrowIfNull(items);

        var builder = new OrderBuilder(_orderFactory, orderType, isExpress);

        foreach (var (menuItemId, quantity) in items)
        {
            var menuItem = _menu.GetItem(menuItemId);
            builder.AddMenuItem(menuItem, quantity);
        }

        if (preferences is not null)
        {
            foreach (var preference in preferences)
            {
                builder.AddPreference(preference);
            }
        }

        var order = builder.Build();
        _orders[order.Id] = order;
        return order.Id;
    }

    public void SubscribeToOrder(Guid orderId, IOrderObserver observer)
    {
        GetOrder(orderId).Subscribe(observer);
    }

    public decimal CalculateTotal(Guid orderId)
    {
        return _priceCalculator.Calculate(GetOrder(orderId));
    }

    public string GetStatus(Guid orderId)
    {
        return GetOrder(orderId).State.Name;
    }

    public void AdvanceStatus(Guid orderId)
    {
        GetOrder(orderId).AdvanceState();
    }

    public Order GetOrder(Guid orderId)
    {
        if (!_orders.TryGetValue(orderId, out var order))
        {
            throw new KeyNotFoundException("Заказ не найден.");
        }

        return order;
    }
}
