namespace FluktFraAnlegget.Interface;

public static class ControlInterface
{
    // statisk klasse for input

    public static int GetChoiceInput(string inputDescription)
    {
        ConsolePlus.WriteLine(inputDescription, ConsoleColor.Yellow);
        string input = ConsolePlus.ReadLine(ConsoleColor.White);

        switch(input.ToUpper())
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
}