using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget.Area;

public class Location
{
    public string Name { get; }
    public string Description { get; private set; }
    public string? LockedMessage { get; private set; }
    public int ItemIdToUnlock { get; private set; }

    private List<Item> _itemsInRoom;
    public Dictionary<Location, bool> Connections { get; private set; }
    
    public Location(string name, string description, Item[] itemsInRoom)
    {
        Name = name;
        Description = description;
        Connections = new();
        _itemsInRoom = itemsInRoom.ToList();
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
        roomDescription += Description + "\n";
        string numItems = string.Empty;
        if(_itemsInRoom.Count > 0)
        {
            string num = _itemsInRoom.Count == 1 ? "A single item is found in this room: \n" : "A variety of items are found in this room: \n";
            numItems += num;
            foreach(Item item in _itemsInRoom)
            {
                numItems += $"{item.Name}\n";
            }
        }

        string numDoors = Connections.Count == 1 ? "One door can be found in this room:\n" : "A few doors can be found in this room:\n";

        foreach(Location room in Connections.Keys)
        {
            numDoors += $"A door marked {room.Name}\n";
        }

        return [roomDescription, numItems, numDoors];
    }

    public Item[] GetAllItems()
    {
        if(_itemsInRoom.Count > 0) return _itemsInRoom.ToArray();
        return [];
    }

    // Fjernar gjenstand frå rommet
    public void TakeItem(Item item) => _itemsInRoom.Remove(item);
}