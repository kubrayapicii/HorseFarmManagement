using HorseFarmManagement.Models;
using HorseFarmManagement.Enums;
namespace HorseFarmManagement;


class Program
{
    static void Main(string[] args)
    {
        SchoolHorse schoolHorse = new SchoolHorse()
        {
            Id = 1,
            Name = "Queen", 
            Age =8, 
            WeightKg= 550.00, 
            BreedType = HorseBreedType.Horse,
            Level= ExperienceLevel.Beginner ,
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

        Console.WriteLine(schoolHorse.GetInfo());
        Console.WriteLine(boardingHorse.GetInfo());
    }
}
