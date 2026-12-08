using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Area;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

public class Game
{
    public readonly Map Map;
    public Inventory Inventory { get; private set; }

    private bool _isRunning = true;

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

        Run();
    }

    private void Run()
    {
        while(_isRunning)
        {
            Console.WriteLine();
            int choice = ControlInterface.GetChoiceInput($"You are currently in {Map.CurrentLocation.Name}. What will you do?");
            EvaluateChoice(choice);
        }

        ConsolePlus.WriteLine("DEBUG RUN END", ConsoleColor.Magenta);
    }

    // Evaluerar returnert valg og kallar riktig metode
    private void EvaluateChoice(int choice)
    {
        switch(choice)
        {
            case 0:
                ConsolePlus.WriteLine("Command not recognized", ConsoleColor.Red);
                break;
            case 1:
                DescribeRoom();
                break;
            case 2:
                Move();
                break;

            case 9:
                _isRunning = false;
                break;
        }
    }

    private void DescribeRoom()
    {
        string[] description = Map.CurrentLocation.GetRoomDescription();
        ConsolePlus.WriteLine(description[0], ConsoleColor.Green);
        ConsolePlus.WriteLine(description[1], ConsoleColor.Cyan);
        ConsolePlus.WriteLine(description[2], ConsoleColor.Magenta);
    }

    // 2 - MOVE
    private void Move()
    {
        List<string> places = new();
        foreach (Location location in Map.CurrentLocation.Connections.Keys)
        {
            places.Add(location.Name.ToUpper());
        }

        int choice = ControlInterface.ListOptions("Move to where?", places.ToArray());

        foreach(Location location in Map.CurrentLocation.Connections.Keys)
        {
            // Størrelsen på array vert returnert dersom valget ikkje eksisterar, dermed har spelaren skrive noko feil så me returnerar
            if(choice == places.Count)
            {
                ConsolePlus.WriteLine("Place not recognized", ConsoleColor.Red);
                return;
            }

            // Ellers sjekk om døra er låst eller ikje
            if(location.Name.ToUpper().Equals(places[choice]))
            {
                if(Map.CurrentLocation.Connections[location] == false)
                {
                    ConsolePlus.WriteLine("The door is locked in some way", ConsoleColor.Red);
                }
                else
                {
                    Map.Move(location);
                }
            }
        }
        
    }
}