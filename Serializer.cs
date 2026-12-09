using FluktFraAnlegget.Area;
using FluktFraAnlegget.Interface;

namespace FluktFraAnlegget;

public class Serializer
{
    private const string PATH = "save.txt";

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

    private string[] SerializeData(Game game)
    {
        Location currentLocation = DataTracker.GetMapData().CurrentLocation;
        List<Location> locationData = DataTracker.GetLocationData();
        List<string> mapData = new();



        

        return [];
    }

    // private string ParseLocationData(Location location)
    // {
    //     string data = $"{location.ItemIdToUnlock}|{location.Powered}";
    // }
}