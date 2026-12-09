using FluktFraAnlegget.Area;

namespace FluktFraAnlegget;

class Program
{
    static void Main(string[] args)
    {
        Game game = new Game(new Map());
        game.Start();
    }
}
