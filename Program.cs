using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

class Program
{
    static void Main(string[] args)
    {
        Inventory invTest = new Inventory();
        Item test1 = new Item("bbbbbb", "wowa wowa");
        Item test2 = new Item("aaaaaaa", "bingle bangle bongle");
        invTest.Add(test1);
        invTest.Add(test2);
        foreach(string n in invTest.GetAllItems()) Console.WriteLine(n);


        Console.WriteLine("End of program");
        Console.ReadKey();
    }
}
