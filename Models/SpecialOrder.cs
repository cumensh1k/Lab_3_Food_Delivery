namespace FoodDeliveryLab3.Models;

public sealed class SpecialOrder : Order
{
    private readonly List<string> _preferences = new();

    public SpecialOrder(bool isExpress)
    {
        IsExpress = isExpress;
    }

    public override bool IsExpress { get; }
    public override IReadOnlyCollection<string> Preferences => _preferences.AsReadOnly();

    public void AddPreference(string preference)
    {
        if (string.IsNullOrWhiteSpace(preference))
        {
            throw new ArgumentException("Пожелания к особому заказу не могут быть пустыми.", nameof(preference));
        }

        _preferences.Add(preference);
    }
}
