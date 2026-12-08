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
        /*
        Treng følgande data:
        -current location
        -items in inventory
        -items removed from rooms
        - door status
        */
        return [];
    }
}