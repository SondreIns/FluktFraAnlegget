using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Area;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

public class Game
{
    public readonly Map Map;
    public Inventory Inventory { get; private set; }

    public Game(Map map)
    {
        Map = map;
        Inventory = new Inventory();
    }

    public void Start()
    {
        // Initialize?
        ConsolePlus.WriteLine("You find yourself in an unknown space, and must escape!", ConsoleColor.Yellow);
        ConsolePlus.Write("Use command ", ConsoleColor.Yellow);
        ConsolePlus.Write("HELP ", ConsoleColor.Green);
        ConsolePlus.WriteLine("to list all commands. Good luck!", ConsoleColor.Yellow);

        //Run();
    }

    private void Run()
    {
        bool running = true;
        while(running)
        {
            // Loop until finished
        }
    }
}