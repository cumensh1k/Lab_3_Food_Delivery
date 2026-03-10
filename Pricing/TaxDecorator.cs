using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Pricing;

public sealed class TaxDecorator : PriceCalculatorDecorator
{
    private readonly decimal _taxRate;

    public TaxDecorator(IPriceCalculator innerCalculator, decimal taxRate) : base(innerCalculator)
    {
        if (taxRate < 0 || taxRate > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(taxRate), "Коэффициент налога должен быть в диапазоне от 0 до 1.");
        }

        _taxRate = taxRate;
    }

    public override decimal Calculate(Order order)
    {
        var currentAmount = InnerCalculator.Calculate(order);
        return currentAmount + (currentAmount * _taxRate);
    }
}
