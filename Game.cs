using FluktFraAnlegget.Area;

namespace FluktFraAnlegget;

public class Game
{
    public readonly Map Map;

    public Game(Map map)
    {
        Map = map;
    }

    public void Start()
    {
        // Initialize?

        Run();
    }

    private void Run()
    {
        bool running = true;
        while(running)
        {
            // Loop until finished
        }
    }
}