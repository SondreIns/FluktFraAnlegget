using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Area;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

public class Game
{
    public Map Map { get; private set; }
    public Inventory Inventory { get; private set; }

    private readonly Serializer _serializer;

    private bool _isRunning = true;

    public Game(Map map)
    {
        Map = map;
        Inventory = new Inventory();
        _serializer = new Serializer();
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
            case 3:
                PickupItem();
                break;
            case 4:
                ListInventory();
                break;
            case 5:
                UseItem();
                break;
            case 6:
                _serializer.Save(this);
                break;
            case 7:
                if(_serializer.Load(this))
                    _isRunning = false;
                break;
            case 8:
                Help();
                break;

            case 9:
                _isRunning = false;
                break;
        }
    }
    // 1 - LOOK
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
                    ConsolePlus.WriteLine(location.LockedMessage, ConsoleColor.Magenta);
                }
                else
                {
                    Map.Move(location);
                }
            }
        }
    }

    // 3 TAKE
    // Brukar svært mykje ToUpper() for verifisering av input (slik at det er case-insensitive). Burde tenka på ein betre verifiseringsmåte
    private void PickupItem()
    {
        if(Map.CurrentLocation.GetAllItems().Length == 0) ConsolePlus.WriteLine("There are no items you can take in this room", ConsoleColor.Red);
        else
        {
            string[] namesOfItems = Map.CurrentLocation.GetAllItems().Select(n => n.Name.ToUpper()).ToArray();
            int itemToTake = ControlInterface.ListOptions("Take which item?", namesOfItems);

            if(itemToTake == namesOfItems.Length)
            {
                Console.WriteLine(namesOfItems[0]);
                ConsolePlus.WriteLine("No such item", ConsoleColor.Red);
                return;
            }
            else
            {
                Item item = Map.CurrentLocation.GetAllItems()[itemToTake];
                Inventory.Add(item);
                Map.CurrentLocation.TakeItem(item);
                ConsolePlus.WriteLine($"Added {item.Name} to inventory", ConsoleColor.Green);
            }
        }
    }

    // 4 - INVENTORY
    private void ListInventory()
    {
        ConsolePlus.WriteLine("-------INVENTORY-------", ConsoleColor.Cyan);
        foreach(Item item in Inventory.GetAllItems())
        {
            ConsolePlus.WriteLine("---" + item.Name + "---", ConsoleColor.Green);
            ConsolePlus.WriteLine("-" + item.Description, ConsoleColor.DarkGreen);
            Console.WriteLine();
        }
    }

    // 5 - USE
    // begynnar å verte svært mykje koderepetisjon no...
    private void UseItem()
    {
        if(Inventory.GetAllItems().Length == 0 && !Map.CurrentLocation.Name.Equals("Generator room"))
        {
            ConsolePlus.WriteLine("You have no items you can use", ConsoleColor.Red);
            return;
        }

        List<string> itemsInInventory = new();

        bool powerToggle = false;
        if (Map.CurrentLocation.Name.Equals("Generator room"))
        {
            itemsInInventory.Add("POWER TOGGLE");
            powerToggle = true;
        }

        foreach (Item item in Inventory.GetAllItems())
        {
            itemsInInventory.Add(item.Name.ToUpper());
        }

        int itemToUse = ControlInterface.ListOptions("Use which item?", itemsInInventory.ToArray());

        // Lat implementering av power toggle, måtte skreve om mykje dersom eg skulle gjort det "riktig"
        // Masse masse problemer med denna implementeringen
        if(itemToUse == 0 && powerToggle)
        {
            if(itemsInInventory[itemToUse].ToUpper().Equals("POWER TOGGLE"))
            {
                if(Map.GetExit.Powered)
                {
                    ConsolePlus.WriteLine("Power has been shut off", ConsoleColor.Cyan);
                    Map.GetExit.Powered = false;
                }
                else
                {
                    ConsolePlus.WriteLine("Power has been turned on", ConsoleColor.Cyan);
                    Map.GetExit.Powered = true;
                }

                return;
            }
        }
        if(powerToggle) itemsInInventory.RemoveAt(0);

        //-----------------------------------------------------------------------------

        if(itemToUse == itemsInInventory.Count)
        {
            ConsolePlus.WriteLine("No such item", ConsoleColor.Red);
        }

        else
        {

            List<string> places = new();
            foreach (Location location in Map.CurrentLocation.Connections.Keys)
            {
                places.Add(location.Name.ToUpper());
            }
            int useOnWhat = ControlInterface.ListOptions($"Use {Inventory.GetAllItems()[itemToUse].Name} on what?", places.ToArray());
            if(useOnWhat == places.Count)
            {
                ConsolePlus.WriteLine("No such door to use item on", ConsoleColor.Red);
            }
            else
            {
                List<Location> locations = Map.CurrentLocation.Connections.Keys.ToList();
                if(locations[useOnWhat].ItemIdToUnlock == Inventory.GetItem(itemToUse).ItemID)
                {
                    // Power toggle latskap her og
                    if(Inventory.GetItem(itemToUse).Name.Equals("KeyCard"))
                    {
                        if(locations[useOnWhat].Powered)
                        {

                            ConsolePlus.WriteLine("Door was unlocked!", ConsoleColor.Green);
                            Map.CurrentLocation.Connections[locations[useOnWhat]] = true;
                            Inventory.Remove(Inventory.GetItem(itemToUse));
                            _isRunning = false;
                            Win();
                            return;
                        }
                        else
                        {
                            ConsolePlus.WriteLine("Nothing happened. The keycard reader seems to be unpowered", ConsoleColor.Red);
                            return;
                        }
                    }

                    ConsolePlus.WriteLine("Door was unlocked!", ConsoleColor.Green);
                    Map.CurrentLocation.Connections[locations[useOnWhat]] = true;
                    Inventory.Remove(Inventory.GetItem(itemToUse));
                }
                else
                {
                    ConsolePlus.WriteLine($"Cannot use {Inventory.GetItem(itemToUse).Name} on {locations[useOnWhat].Name}", ConsoleColor.Red);
                }
            }
        }
    }

    // 8 - HELP
    // Alternerar fargar for lett visuell separasjon mellom kommandoane
    private void Help()
    {
        ConsolePlus.WriteLine("Full list of commands:", ConsoleColor.Yellow);
        ConsolePlus.WriteLine("- LOOK", ConsoleColor.Green);
        ConsolePlus.WriteLine("- MOVE", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- TAKE", ConsoleColor.Green);
        ConsolePlus.WriteLine("- INVENTORY", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- USE", ConsoleColor.Green);
        ConsolePlus.WriteLine("- SAVE", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- LOAD", ConsoleColor.Green);
        ConsolePlus.WriteLine("- HELP", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- QUIT", ConsoleColor.Green);
    }

    private void Win()
    {
        Console.WriteLine("eeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee");
    }
}