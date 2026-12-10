using FluktFraAnlegget.Area;
using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

public class Serializer
{
    private const string PATH = "save.txt";
    private const string DATA_SPLITTER = "$$$$$$$$$$";

    // Lagrar data i ei tekstfil.
    public void Save()
    {
        File.WriteAllLines(PATH, SerializeData());
        ConsolePlus.WriteLine("Game saved!", ConsoleColor.Green);
    }

    // Lastar inn lagra data. Item objekter vert lagd på nytt, medan location data vert berre oppdatert
    public void Load(Game game)
    {
        if(!File.Exists(PATH))
        {
            ConsolePlus.WriteLine("No saved file found", ConsoleColor.Red);
            return;
        }

        string fullData = File.ReadAllText(PATH);
        string[] splitData = fullData.Split(DATA_SPLITTER);

        string currentLocationName = splitData[0];
        List<Location> locations = CreateAllLocations(splitData[1]);
        game.Map.LoadData(locations, currentLocationName);

        if(!splitData[2].Equals(string.Empty))
        {
            List<Item> items = CreateAllitems(splitData[2]);
            game.Inventory.LoadInventory(items);
        }

        ConsolePlus.WriteLine("Game loaded!", ConsoleColor.Green);
    }

    // Hentar all data og gjer det om til eit stringArray som kan lagrast som tekst
    private string[] SerializeData()
    {
        string currentLocation = DataTracker.GetMapData().CurrentLocation.Name;
        List<Location> locationData = DataTracker.GetLocationData();
        List<Item> inventory = DataTracker.GetInventoryData().GetAllItems().ToList();

        List<string> mapData = new();
        mapData.Add(currentLocation +  DATA_SPLITTER);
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
        return $"{location.IsLocked}|{location.Powered}|{location.ItemsTaken}";
    }

    private string ParseItemData(Item item)
    {
        return $"{item.Name}|{item.Description}|{item.ItemID}";
    }

    private Location CreateLocationObject(string inputData)
    {
        string[] locationData = inputData.Split("|");
        bool isLocked = locationData[0].Equals("True");
        bool powered = locationData[1].Equals("True");
        bool itemsTaken = locationData[2].Equals("True");

        Location result = new Location(string.Empty, string.Empty, [new Item("", "", 0, false)], isLocked)
        {
            IsLocked = isLocked,
            Powered = powered
        };
        if (itemsTaken) result.ClearItems();

        return result;
    }

    private Item CreateItemObject(string inputData)
    {
        string[] itemData = inputData.Split('|');
        string name = itemData[0];
        string description = itemData[1];
        int itemID = int.Parse(itemData[2]);

        return new Item(name, description, itemID, false);
    }

    // To nesten identiske metodar her
    // Føler eg burde kunne gjere det om til 1 metode med funcs/delegates
    // men eg slit med å få det til.
    // Kan bruke List<object> men hovudproblemet er createlocationobject/createitemobject
    private List<Location> CreateAllLocations(string inputData)
    {
        List<Location> locations = new();
        string[] locationData = inputData.Split(Environment.NewLine);
        foreach (string item in locationData)
        {
            if(item.Equals(string.Empty)) continue;
            locations.Add(CreateLocationObject(item));
        }

        return locations;
    }

    private List<Item> CreateAllitems(string inputData)
    {
        List<Item> items = new();
        string[] itemData = inputData.Split(Environment.NewLine);
        foreach(string item in itemData)
        {
            if(item.Equals(string.Empty)) continue;
            items.Add(CreateItemObject(item));
        }

        return items;
    }

    // Dette er det beste eg har kome fram til ang. å gjere dei to forrige metodane om til ein metode
    // men eg synest ikkje det er spesielt mykje betre.
    // Lett å gjere noko feil dersom ein referer til object baseklassen...
    // Denne kan også kun ta to typar pga. bool input, som er litt lite
    // og vist eg ville ha fleir, måtte eg ha endra på metoden kvar gong
    private List<object> CreateAll(string inputData, bool isLocation)
    {
        List<object> result = new();
        string[] data = inputData.Split(Environment.NewLine);

        foreach(string item in data)
        {
            if(isLocation)
            {
                result.Add(CreateLocationObject(item));
            }
            else
            {
                result.Add(CreateItemObject(item));
            }
        }
        return result;
    }
}