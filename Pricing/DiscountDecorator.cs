using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Pricing;

public sealed class DiscountDecorator : PriceCalculatorDecorator
{
    private readonly decimal _discountRate;

    public DiscountDecorator(IPriceCalculator innerCalculator, decimal discountRate) : base(innerCalculator)
    {
        if (discountRate < 0 || discountRate > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Коэффициент скидки должен быть в диапазоне от 0 до 1.");
        }

        _discountRate = discountRate;
    }

    public override decimal Calculate(Order order)
    {
        var currentAmount = InnerCalculator.Calculate(order);
        return currentAmount - (currentAmount * _discountRate);
    }
}
