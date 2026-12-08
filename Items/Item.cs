namespace FluktFraAnlegget.Items;

public class Item
{
    public string Name { get; }
    public string Description { get; }
    public int ItemID { get; }

    public Item(string name, string description, int itemID)
    {
        Name = name;
        Description = description;
        ItemID = itemID;
    }
}