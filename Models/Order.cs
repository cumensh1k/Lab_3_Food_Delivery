using FoodDeliveryLab3.Observers;
using FoodDeliveryLab3.States;

namespace FoodDeliveryLab3.Models;

public abstract class Order
{
    private readonly List<OrderItem> _items = new();
    private readonly List<IOrderObserver> _observers = new();

    protected Order()
    {
        Id = Guid.NewGuid();
        State = new PreparingState();
    }

    public Guid Id { get; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public IOrderState State { get; private set; }

    public virtual bool IsExpress => false;
    public virtual IReadOnlyCollection<string> Preferences => Array.Empty<string>();

    public void AddItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
    }

    public void AdvanceState()
    {
        State.Handle(this);
    }

    internal void ChangeState(IOrderState newState)
    {
        ArgumentNullException.ThrowIfNull(newState);

        var oldStateName = State.Name;
        State = newState;

        foreach (var observer in _observers)
        {
            observer.OnOrderStateChanged(this, oldStateName, newState.Name);
        }
    }
}
