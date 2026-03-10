namespace FoodDeliveryLab3.Models;

public sealed class StandardOrder : Order
{
    public override bool IsExpress => false;
}
