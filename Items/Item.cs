namespace FluktFraAnlegget.Items;

public class Item
{
    public string Name { get; }
    public string Description { get; }
    public int ItemID { get; }
    public bool CanPickup { get; }

    public Item(string name, string description, int itemID, bool canPickup)
    {
        Name = name;
        Description = description;
        ItemID = itemID;
        CanPickup = canPickup;
    }
}