using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget.Area;

public class Location
{
    public string Name { get; }
    public string Description { get; private set; }
    public string LockedMessage { get; private set; } = string.Empty;
    public int ItemIdToUnlock { get; private set; }
    public bool Powered { get; set; } = true;

    private List<Item> _itemsInRoom;
    public Dictionary<Location, bool> Connections { get; private set; }
    
    public Location(string name, string description, Item[] itemsInRoom)
    {
        Name = name;
        Description = description;
        Connections = new();
        _itemsInRoom = itemsInRoom.ToList();
        //DataTracker.Add(this);
    }

    public Location(string name, string description)
    {
        Name = name;
        Description = description;
        Connections = new();
        _itemsInRoom = new();
    }

    // bool indikerar om dette rommet er låst eller ikkje
    public void SetConnections(Dictionary<Location, bool> connections)
    {
        Connections = connections;
    }

    // Indikerar kva objet som trengst for å opna ei dør, samt ein beskrivelse av døra for hint
    public void SetLock(string message, int itemIdToUnlock)
    {
        LockedMessage = message;
        ItemIdToUnlock = itemIdToUnlock;
    }

    // Full beskrivelse av rom, inkl. ting ein kan finna. 
    public string[] GetRoomDescription()
    {
        string roomDescription = string.Empty;
        roomDescription += Description;
        string numItems = string.Empty;
        if(_itemsInRoom.Count > 0)
        {
            string num = _itemsInRoom.Count == 1 ? "A single item is found in this room:" : "A variety of items are found in this room:";
            numItems += num;
            foreach(Item item in _itemsInRoom)
            {
                numItems += $"\n{item.Name}";
            }
        }

        string numDoors = Connections.Count == 1 ? "One door can be found in this room:" : "A few doors can be found in this room:";

        foreach(Location room in Connections.Keys)
        {
            numDoors += $"\nA door marked {room.Name}";
        }

        return [roomDescription, numItems, numDoors];
    }

    public Item[] GetAllItems()
    {
        if(_itemsInRoom.Count > 0) return _itemsInRoom.ToArray();
        return [];
    }

    // Fjernar gjenstand frå rommet. Unødvendig å presisera når det kun er 1 gjenstand per rom, men det gjer det vanskelegare å sletta item med eit uhell
    public void TakeItem(Item item) => _itemsInRoom.Remove(item);

    // Fjernar items fullstendig
    public void ClearItem() => _itemsInRoom = new();
}