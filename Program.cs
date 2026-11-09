using HorseFarmManagement.Models;
using HorseFarmManagement.Enums;
using HorseFarmManagement.Helpers;
namespace HorseFarmManagement;


class Program
{
    static void Main(string[] args)
    {
        SchoolHorse schoolHorse = new SchoolHorse()
        {
            Id = 1,
            Name = "Queen",
            Age = 8,
            WeightKg = 550.00,
            BreedType = HorseBreedType.Horse,
            Level = ExperienceLevel.Beginner,
            MaxDailyLessons = 6
        };

        BoardingHorse boardingHorse = new BoardingHorse()
        {
            Id = 2,
            Name = "Fırtına",
            Age = 5,
            WeightKg = 560.00,
            BreedType = HorseBreedType.Horse,
            Level = ExperienceLevel.Intermediate,
            OwnerName = "Kübra Yapıcı",
            MonthlyFee = 35000m
        };
        Rider rider = new Rider()
        {
            Id = 1,
            FullName = "Melike Orak",
            Age = 35,
            PhoneNumber = "05348923408",
            WeightKg = 70,
            Level = ExperienceLevel.Advanced
        };
        Stall stall1 = new Stall()
        {
            Id = 001,
            StallNumber = "A-3",
            CurrentHorse = schoolHorse
        };
        Stall stall2 = new Stall()
        {
            StallNumber = "B-1"
        };

        Console.WriteLine(schoolHorse.GetInfo());
        Console.WriteLine(boardingHorse.GetInfo());
        Console.WriteLine(rider.GetInfo());
        Console.WriteLine(stall1.GetInfo());
        Console.WriteLine(stall2.GetInfo());

        ConsoleHelper.WriteTitle("at ekleme");
        int horseAge = InputHelper.ReadInt("Atın yaşı: ");
        Console.WriteLine(horseAge);
        string horseName = InputHelper.ReadString("Atın adı: ");
        Console.WriteLine(horseName);
        ConsoleHelper.WriteSuccess("At bilgileri alındı.");
    }
}
