using FoodDeliveryLab3.Models;
using FoodDeliveryLab3.States;

namespace FoodDeliveryLab3.Tests;

public sealed class OrderStateTests
{
    [Fact]
    public void NewOrder_StartsInPreparingState()
    {
        var order = new StandardOrder();

        Assert.IsType<PreparingState>(order.State);
    }

    [Fact]
    public void AdvanceState_FromPreparing_MovesToDelivering()
    {
        var order = new StandardOrder();

        order.AdvanceState();

        Assert.IsType<DeliveringState>(order.State);
    }

    [Fact]
    public void AdvanceState_FromDelivering_MovesToCompleted()
    {
        var order = new StandardOrder();

        order.AdvanceState();
        order.AdvanceState();

        Assert.IsType<CompletedState>(order.State);
    }

    [Fact]
    public void AdvanceState_FromCompleted_ThrowsException()
    {
        var order = new StandardOrder();

        order.AdvanceState();
        order.AdvanceState();

        Assert.Throws<InvalidOperationException>(() => order.AdvanceState());
    }
}
