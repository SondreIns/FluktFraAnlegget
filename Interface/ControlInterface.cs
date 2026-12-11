namespace FluktFraAnlegget.Interface;

public static class ControlInterface
{
    public static int GetChoiceInput(string inputDescription)
    {
        ConsolePlus.WriteLine(inputDescription, ConsoleColor.Yellow);
        string input = ConsolePlus.ReadLine(ConsoleColor.White);
        
        // Brukar sjeldent switch statement på denne måten, greit å prøva
        return input.ToUpper() switch
        {
            "LOOK" => 1,
            "MOVE" => 2,
            "TAKE" => 3,
            "INVENTORY" => 4,
            "USE" => 5,
            "SAVE" => 6,
            "LOAD" => 7,
            "HELP" => 8,
            "QUIT" => 9,
            _ => 0,
        };
        // 0 = invalid command
    }

    // vert brukt til å liste både ting ein kan plukka opp (take), ka ein kan bruka ting på (use), og kor ein kan gå (move)
    // Størrelsen på array vert returnert dersom valget ikkje eksisterar, ein lett måte å kontrollere kva som skjer om spelaren skriv noko feil
    public static int ListOptions(string inputDescription, string[] choices)
    {
        ConsolePlus.WriteLine(inputDescription, ConsoleColor.Yellow);
        for (int i = 0; i < choices.Length; i++)
        {
            ConsolePlus.WriteLine($"{i + 1}) - " + choices[i], ConsoleColor.White);
        }

        string? input = ConsolePlus.ReadLine(ConsoleColor.Yellow);
        if (choices.Contains(input.ToUpper())) return choices.IndexOf(input.ToUpper());
        else if (int.TryParse(input, out int result) && result > 0 && result <= choices.Length) return result - 1;

        return choices.Length;
    }

    public static void ListAllCommands()
    {
        // Alternerar fargar for lett visuell separasjon mellom kommandoane
        ConsolePlus.WriteLine("Full list of commands:", ConsoleColor.Yellow);
        ConsolePlus.WriteLine("- LOOK", ConsoleColor.Green);
        ConsolePlus.WriteLine("- MOVE", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- TAKE", ConsoleColor.Green);
        ConsolePlus.WriteLine("- INVENTORY", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- USE", ConsoleColor.Green);
        ConsolePlus.WriteLine("- SAVE", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- LOAD", ConsoleColor.Green);
        ConsolePlus.WriteLine("- HELP", ConsoleColor.Cyan);
        ConsolePlus.WriteLine("- QUIT", ConsoleColor.Green);
        Console.WriteLine();
        ConsolePlus.WriteLine("Tip - Commands are not case sensitive!", ConsoleColor.Magenta);
    }
}