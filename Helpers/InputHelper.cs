namespace HorseFarmManagement.Helpers;

public static class InputHelper
{
    public static int ReadInt(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            if(int.TryParse(Console.ReadLine(), out int number))
            {
                return number;
            }
            ConsoleHelper.WriteError("Geçersiz giriş. Lütfen bir tam sayı girin.");
        }
    }
    public static string ReadString(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if(!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
            ConsoleHelper.WriteError("Bu alan boş bırakılamaz.");
        }
    }
}
