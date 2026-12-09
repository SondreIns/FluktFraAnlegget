using FluktFraAnlegget.Area;
using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

public class Serializer
{
    private const string PATH = "save.txt";
    private const string DATA_SPLITTER = "$$$$$$$$$$";

    public void Save(Game game)
    {
        
    }

    public bool Load(Game game)
    {
        if(!File.Exists(PATH))
        {
            ConsolePlus.WriteLine("No saved file found", ConsoleColor.Red);
            return false;
        }

        return true;
    }

    private string[] SerializeData()
    {
        Location currentLocation = DataTracker.GetMapData().CurrentLocation;
        List<Location> locationData = DataTracker.GetLocationData();
        List<Item> inventory = DataTracker.GetInventoryData().GetAllItems().ToList();

        List<string> mapData = new();
        mapData.Add(ParseLocationData(currentLocation));
        foreach(Location location in locationData)
        {
            mapData.Add(ParseLocationData(location));
        }

        List<string> itemData = new();
        foreach(Item item in inventory)
        {
            itemData.Add(ParseItemData(item));
        }

        List<string> result = [.. mapData, DATA_SPLITTER, .. itemData];
        
        return result.ToArray();
    }

    private string ParseLocationData(Location location)
    {
        return $"{location.ItemIdToUnlock}|{location.IsLocked}|{location.Powered}|{location.ItemsTaken}";
    }

    private string ParseItemData(Item item)
    {
        return $"{item.Name}|{item.Description}|{item.ItemID}|{item.CanPickup}";
    }
}