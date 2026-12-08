using System.Collections;
using FluktFraAnlegget.Items;

namespace FluktFraAnlegget.Interface;

public static class ControlInterface
{
    // statisk klasse for input

    public static int GetChoiceInput(string inputDescription)
    {
        ConsolePlus.WriteLine(inputDescription, ConsoleColor.Yellow);
        string input = ConsolePlus.ReadLine(ConsoleColor.White);

        switch (input.ToUpper())
        {
            case "LOOK":
                return 1;
            case "MOVE":
                return 2;
            case "TAKE":
                return 3;
            case "INVENTORY":
                return 4;
            case "USE":
                return 5;
            case "SAVE":
                return 6;
            case "LOAD":
                return 7;
            case "HELP":
                return 8;
            case "QUIT":
                return 9;
            default:
                return 0;
        }

        // 0 = invalid command
    }

    // vert brukt til å liste både ting ein kan plukka opp (take), ka ein kan bruka ting på (use), og kor ein kan gå (move)
    public static int ListOptions(string inputDescription, string[] choices)
    {
        ConsolePlus.WriteLine(inputDescription, ConsoleColor.Yellow);
        for (int i = 0; i < choices.Length; i++)
        {
            ConsolePlus.WriteLine("- " + choices[i], ConsoleColor.White);
        }

        string? input = ConsolePlus.ReadLine(ConsoleColor.Yellow);
        if (choices.Contains(input.ToUpper())) return choices.IndexOf(input.ToUpper());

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
    }
}