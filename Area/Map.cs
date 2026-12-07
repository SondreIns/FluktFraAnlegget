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

        _locations[0].SetConnections([_locations[1]]);

        // Sett current location til startrommet
        _currentLocation = _locations[0];
    }
}
