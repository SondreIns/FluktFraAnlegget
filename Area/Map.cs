using FluktFraAnlegget.Items;

namespace FluktFraAnlegget.Area;

public class Map
{
    private List<Location> _locations = [];
    public Location CurrentLocation { get; private set; }
    public List<Location> Locations => _locations.ToList();

    public Map()
    {
        InitializeLocations();

        // Sett current location til startrommet
        CurrentLocation = _locations[0];

        DataTracker.Add(this, _locations);
    }

    // Bytt rom
    public void Move(Location location)
    {
        CurrentLocation = location;
    }

    // Hent exit, både for å sjekka om den har straum eller ikkje, samt for å sjekka om spelaren har vunne
    public Location GetExit() => _locations.First(l => l.Name.Equals("Entry hall"));

    // Lastar inn data om locations, endrar på dei slik at det matchar med lagra data
    public void LoadData(List<Location> locations, string currentLocation)
    {
        InitializeLocations();

        for (int i = 0; i < _locations.Count; i++)
        {
            _locations[i].LoadRoomData(locations[i]);
        }

        CurrentLocation = _locations.First(n => n.Name.Equals(currentLocation));
    }


    // Originalt var både initializelocations og setupconnections i constructor, lagde separate metodar slik at dei kan brukast igjen når data vert lasta
    private void InitializeLocations()
    {
        _locations = [
            // Storage ID 0
            new Location("Storage", "A sparsely lit room covered in cardboard boxes and various papers. Shelves line the walls, mostly empty exept for the occasional box",
            [new Item("Rock", "A loose rock, once a part of the surrounding wall.", 1, true)], false),
            // Lobby ID 1
            new Location("Lobby", "The main lobby of the structure, a mostly empty room serving as a crossroads to other sectors", false),
            // Generator room ID 2
            new Location("Generator room", "A room with a generator and a power toggle for said generator",
            [new Item("Power toggle", "A power toggle", 4, false)], true),
            // Laboratory room ID 3
            new Location("Laboratory", "A derelict lab, littered with overturned tables and glass beakers",
            [new Item("KeyCard", "A faded keycard", 3, true)], false),
            // Closet room ID 4
            new Location("Supply closet", "A cramped supply closet, seemingly raided",
            [new Item("Key", "An old and rusted key.", 2, true)], true),
            // Entry hall ID 5
            new Location("Entry hall", "The entry hall. The exit is in sight!", true)
            ];

        SetupConnections();
    }

    private void SetupConnections()
    {
        // [0] STORAGE: Lobby(id 1)
        _locations[0].SetConnections(new List<Location>()
        {
            {_locations[1]}
        });

        // [1] LOBBY: Storage(id 0), generator room (id 2), laboratory (id 3), entry hall (id 5)
        _locations[1].SetConnections(new List<Location>()
        {
            {_locations[0]},
            {_locations[2]},
            {_locations[3]},
            {_locations[5]}
        });

        // [2] GENERATOR ROOM: lobby ( id 1)
        _locations[2].SetConnections(new List<Location>()
        {
            {_locations[1]}
        });
        _locations[2].SetLock("A key is needed", 2);

        // [3] LAB: Lobby(id 1), supply closet (id 4)
        _locations[3].SetConnections(new List<Location>()
        {
            {_locations[1]},
            {_locations[4]}
        });

        // [4] SUPPLY CLOSET: Laboratory (id 3)
        _locations[4].SetConnections(new List<Location>()
        {
            {_locations[3]}
        });
        _locations[4].SetLock("The lock appears to be old and rusted", 1);

        // [5] ENTRY HALL
        _locations[5].SetConnections(new List<Location>()
        {
           {_locations[1]}
        });
        _locations[5].SetLock("A keycard is needed", 3);
        _locations[5].Powered = false;
    }
}
