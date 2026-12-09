using FluktFraAnlegget.Items;

namespace FluktFraAnlegget.Area;

public class Map
{
    private List<Location> _locations;
    public Location CurrentLocation { get; private set; }
    public List<Location> Locations => _locations.ToList();

    // Ganske svær constructor. Burde kanskje separert dette ut i fleire metodar for å gjera ting meir oversiktleg
    public Map()
    {
        _locations = [
            // Storage ID 0
            new Location("Storage", "A sparsely lit room covered in cardboard boxes and various papers. Shelves line the walls, mostly empty exept for the occasional box",
            [new Item("Rock", "A loose rock, once a part of the surrounding wall.", 1, true)]),
            // Lobby ID 1
            new Location("Lobby", "The main lobby of the structure, a mostly empty room serving as a crossroads to other sectors"),
            // Generator room ID 2
            new Location("Generator room", "A room with a generator and a power toggle for said generator",
            [new Item("Power toggle", "A power toggle", 4, false)]),
            // Laboratory room ID 3
            new Location("Laboratory", "A derelict lab, littered with overturned tables and glass beakers",
            [new Item("KeyCard", "A faded keycard", 3, true)]),
            // Closet room ID 4
            new Location("Supply closet", "A cramped supply closet, seemingly raided", 
            [new Item("Key", "An old and rusted key.", 2, true)]),
            // Entry hall ID 5
            new Location("Entry hall", "The entry hall. The exit is in sight!")
        ];

        // STORAGE: Lobby(id 1)
        _locations[0].SetConnections(new Dictionary<Location, bool>() 
        {
            {_locations[1], true}
        });

        // LOBBY: Storage(id 0), generator room (id 2), laboratory (id 3)
        _locations[1].SetConnections(new Dictionary<Location, bool>()
        {
            {_locations[0], true},
            {_locations[2], false},
            {_locations[3], true},
            {_locations[5], false}
        });
        
        // GENERATOR ROOM: lobby ( id 1)
        _locations[2].SetConnections(new Dictionary<Location, bool>()
        {
            {_locations[1], true}
        });
        _locations[2].SetLock("A key is needed", 2);

        // LAB: Lobby(id 1), supply closet (id 4)
        _locations[3].SetConnections(new Dictionary<Location, bool>()
        {
            {_locations[1], true},
            {_locations[4], false}
        });

        // SUPPLY CLOSET: Laboratory (id 3)
        _locations[4].SetConnections(new Dictionary<Location, bool>()
        {
            {_locations[3], true}
        });
        _locations[4].SetLock("The lock appears to be old and rusted", 1);
        
        // ENTRY HALL
        _locations[5].SetConnections(new Dictionary<Location, bool>()
        {
           {_locations[1], true} 
        });
        _locations[5].SetLock("A keycard is needed", 3);
        _locations[5].Powered = false;

        // Sett current location til startrommet
        CurrentLocation = _locations[0];

        DataTracker.Add(this, _locations);
    }

    public void LoadState(List<Location> locations)
    {
        _locations = locations.ToList();
    }

    // Bytt rom
    public void Move(Location location)
    {
        CurrentLocation = location;
    }

    // Hent exit, både for å sjekka om den har straum eller ikkje, samt for å sjekka om spelaren har vunne
    public Location GetExit() => _locations.First(l => l.Name.Equals("Entry hall"));

    public void LoadData(Map map, List<Location> locations)
    {
        _locations = locations;
        CurrentLocation = map.CurrentLocation;
    }
}
