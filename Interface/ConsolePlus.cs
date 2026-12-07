namespace FluktFraAnlegget.Interface;

public static class ConsolePlus
{
    // Console.WriteLine med fargeinput
    public static void WriteLine(string msg, ConsoleColor col)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = col;
        Console.WriteLine(msg);
        Console.ForegroundColor = original;
    }

    // Console.Write med fargeinput
    public static void Write(string msg, ConsoleColor col)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = col;
        Console.Write(msg);
        Console.ForegroundColor = original;
    }

    // Console.ReadLine med fargeinput
    // Returnerar string.empty om tom/null mest for å fjerna warning
    public static string ReadLine(ConsoleColor col)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = col;
        string? result = Console.ReadLine();
        Console.ForegroundColor = original;

        if(string.IsNullOrWhiteSpace(result)) return string.Empty;
        return result;
    }
}