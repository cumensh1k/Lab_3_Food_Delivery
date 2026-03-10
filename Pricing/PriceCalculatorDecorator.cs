using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Pricing;

public abstract class PriceCalculatorDecorator : IPriceCalculator
{
    protected PriceCalculatorDecorator(IPriceCalculator innerCalculator)
    {
        InnerCalculator = innerCalculator ?? throw new ArgumentNullException(nameof(innerCalculator));
    }

    protected IPriceCalculator InnerCalculator { get; }

    public abstract decimal Calculate(Order order);
}
