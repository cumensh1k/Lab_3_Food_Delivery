using FoodDeliveryLab3.Models;

namespace FoodDeliveryLab3.Menu;

public sealed class Menu
{
    private readonly Dictionary<Guid, MenuItem> _items = new();

    public IReadOnlyCollection<MenuItem> Items => _items.Values.ToList().AsReadOnly();

    public void AddItem(MenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_items.ContainsKey(item.Id))
        {
            throw new InvalidOperationException("Объект с таким id уже существует в меню.");
        }

        _items[item.Id] = item;
    }

    public MenuItem GetItem(Guid id)
    {
        if (!_items.TryGetValue(id, out var item))
        {
            throw new KeyNotFoundException("Объект из меню не был найден.");
        }

        return item;
    }
}
