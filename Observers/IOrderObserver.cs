using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Observers;

public interface IOrderObserver
{
    void OnOrderStateChanged(Order order, string oldState, string newState);
}
