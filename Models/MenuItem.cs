namespace FoodDeliveryLab3.Models;

public sealed class MenuItem
{
    public Guid Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public MenuItem(Guid id, string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Меню не может быть пустым.", nameof(name));
        }

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Цена должна быть неотрицательной.");
        }

        Id = id;
        Name = name;
        Price = price;
    }
}
