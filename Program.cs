using FluktFraAnlegget.Interface;
using FluktFraAnlegget.Area;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget;

class Program
{
    static void Main(string[] args)
    {
        Game game = new Game(new Map());
        game.Start();


        Console.WriteLine("End of program");
        Console.ReadKey();
    }
}
