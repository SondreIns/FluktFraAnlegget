namespace FluktFraAnlegget.Items;

public class Inventory
{
    private List<Item> _items;

    public Inventory()
    {
        _items = new List<Item>();
    }

    public void Add(Item item) => _items.Add(item);
    public void Remove(Item item) => _items.Remove(item);

    public string[] GetAllItems() => _items.OrderBy(n => n.Name).Select((n, index) => $"{index + 1}) {n.Name}").ToArray();
}