namespace FluktFraAnlegget.Area;

public class Location
{
    public string Name { get; }
    public string Description { get; private set; }

    private Location[]? _connections;
    

    public Location(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public void SetConnections(Location[] connections)
    {
        _connections = connections;
    }

}