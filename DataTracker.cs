using FluktFraAnlegget.Area;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

// Klasse for å halde styr på data som kan lagrast. Dette er eit alternativ til originalplanen eg hadde, der klassar
// held styr på sin eigen status. Har ikkje forsøkt denne metoden før, så eg vil prøve
// Usikker på om Location lista er nødvendig, då map har refe
public static class DataTracker
{
    private static Map _map;
    private static List <Location> _locations = new();
    private static Inventory _inventory;

    static DataTracker()
    {
        _map = new Map();
        _inventory = new Inventory();
    }

    public static void Add(Map map, List<Location> locations)
    {
        _map = map;
        _locations = locations;
    } 
    public static void Add(Inventory inventory) => _inventory = inventory;

    public static Map GetMapData() => _map;
    public static List<Location> GetLocationData() => _locations;
    public static Inventory GetInventoryData() => _inventory;

}