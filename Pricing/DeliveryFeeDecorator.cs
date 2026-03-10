using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Pricing;

public sealed class DeliveryFeeDecorator : PriceCalculatorDecorator
{
    private readonly decimal _standardDeliveryFee;
    private readonly decimal _expressDeliveryFee;

    public DeliveryFeeDecorator(IPriceCalculator innerCalculator, decimal standardDeliveryFee, decimal expressDeliveryFee)
        : base(innerCalculator)
    {
        if (standardDeliveryFee < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(standardDeliveryFee), "Стандартная стоимость доставки не может быть отрицательной.");
        }

        if (expressDeliveryFee < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expressDeliveryFee), "Стоимость экспресс-доставки не может быть отрицательной.");
        }

        _standardDeliveryFee = standardDeliveryFee;
        _expressDeliveryFee = expressDeliveryFee;
    }

    public override decimal Calculate(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var currentAmount = InnerCalculator.Calculate(order);
        var deliveryFee = order.IsExpress ? _expressDeliveryFee : _standardDeliveryFee;

        return currentAmount + deliveryFee;
    }
}
