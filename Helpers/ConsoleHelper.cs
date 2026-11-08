namespace HorseFarmManagement.Helpers;

public static class ConsoleHelper
{
    public static void WriteTitle(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("====================");
        Console.WriteLine(message.ToUpper());
        Console.WriteLine("====================");
        Console.ResetColor();
    }
    public static void WriteError(string message)
    {

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }




}
