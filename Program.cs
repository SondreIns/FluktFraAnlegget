using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Area;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

class Program
{
    static void Main(string[] args)
    {
        Inventory invTest = new Inventory();
        Item test1 = new Item("bbbbbb", "wowa wowa", 33);
        Item test2 = new Item("aaaaaaa", "bingle bangle bongle", 555555555);
        invTest.Add(test1);
        invTest.Add(test2);
        foreach(string n in invTest.GetAllItems()) Console.WriteLine(n);

        Map testMap = new Map();
        string[] room = testMap.CurrentLocation.GetRoomDescription();
        ConsolePlus.WriteLine(room[0], ConsoleColor.Yellow);
        ConsolePlus.WriteLine(room[1], ConsoleColor.Green);
        ConsolePlus.WriteLine(room[2], ConsoleColor.Cyan);

        Game game = new Game(testMap);
        game.Start();


        Console.WriteLine("End of program");
        Console.ReadKey();
    }
}
