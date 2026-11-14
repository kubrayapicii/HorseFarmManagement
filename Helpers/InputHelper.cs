using System.ComponentModel.DataAnnotations;
using System.Globalization;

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
    public static double ReadDouble(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            if(double.TryParse(Console.ReadLine(), out double number))
            {
                return number;
            }
            ConsoleHelper.WriteError("Geçerli bir sayı girin.");
        }
    }
    public static int ReadInt(string prompt, int min, int max)
    {
        while(true)
        {
            int number = ReadInt(prompt);
            if(number >= min && number <= max)
            {
                return number;
            }
            ConsoleHelper.WriteError($"Lütfen {min} ile {max} arasında bir sayı girin.");
        }
    }
    public static decimal ReadDecimal(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            if(decimal.TryParse(Console.ReadLine(), out decimal number))
            {
                return number;
            }
            ConsoleHelper.WriteError("Geçerli bir sayı girin.");
        }
    }
    

}
