namespace FluktFraAnlegget.Items;

public class Inventory
{
    private List<Item> _items;

    public Inventory()
    {
        _items = new List<Item>();
        DataTracker.Add(this);
    }

    public void Add(Item item) => _items.Add(item);
    public void Remove(Item item) => _items.Remove(item);

    public string[] GetAllItemsSorted()
    {
        if(_items.Count == 0) 
            return ["No items in inventory"];

        return _items.OrderBy(n => n.Name).Select((n, index) => $"{index + 1}) {n.Name}\n--{n.Description}--").ToArray();
    }

    public Item[] GetAllItems()
    {
        return _items.ToArray();
    }

    public Item GetItem(int index) => _items[index];

    public void LoadInventory(List<Item> loadedInventory) => _items = loadedInventory;
}