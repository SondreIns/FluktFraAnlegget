namespace FluktFraAnlegget.Area;

public class Location
{
    public string Name { get; }
    public string Description { get; private set; }

    private Dictionary<Location, bool> _connections;
    

    public Location(string name, string description)
    {
        Name = name;
        Description = description;
        _connections = new();
    }

    // bool indikerar om dette rommet er låst eller ikkje
    public void SetConnections(Dictionary<Location, bool> connections)
    {
        _connections = connections;
    }

}