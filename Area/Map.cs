using FluktFraAnlegget.Items;

namespace FluktFraAnlegget.Area;

public class Map
{
    private List<Location> _locations;
    public Location CurrentLocation { get; private set; }

    // Ganske svær constructor. Burde kanskje separert dette ut i fleire metodar for å gjera ting meir oversiktleg
    public Map()
    {
        _locations = [
            // Storage ID 0
            new Location("Storage", "A sparsely lit room covered in cardboard boxes and various papers. Shelves line the walls, mostly empty exept for the occasional box",
            [new Item("Burger", "tiny burger"), new Item("smartphone", "wtf is this shit")]),
            // Lobby ID 1
            new Location("Lobby", "dummy description"),
            // Generator room ID 2
            new Location("Generator room", "scrediption")
        ];

        // Connections for storage: Lobby(id 1)
        _locations[0].SetConnections(new Dictionary<Location, bool>() {{_locations[1], true}});

        // Connections for lobby: Storage(id 0), generator room (id 2)
        _locations[1].SetConnections(new Dictionary<Location, bool>()
        {
            {_locations[0], true},
            {_locations[2], false}
        });
        // Sett current location til startrommet
        CurrentLocation = _locations[0];
    }
}
