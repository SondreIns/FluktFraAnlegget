namespace FluktFraAnlegget.Area;

public class Map
{
    private List<Location> _locations;
    private Location _currentLocation;

    public Map()
    {
        _locations = [
            new Location("Storage", "dummy description"),
            new Location("Lobby", "dummy description")
        ];

        // Connections for storage: Lobby(id 1)
        _locations[0].SetConnections(new Dictionary<Location, bool>() {{_locations[1], true}});

        // Connections for lobby: Storage(id 0), 

        // Sett current location til startrommet
        _currentLocation = _locations[0];
    }
}
