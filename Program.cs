using HorseFarmManagement.Models;
using HorseFarmManagement.Enums;
using HorseFarmManagement.Helpers;
using HorseFarmManagement.Repositories;

namespace HorseFarmManagement;


class Program
{
    static void Main(string[] args)
    {
        Repository<Horse> horseRepository = new Repository<Horse>();
        Repository<Rider> riderRepository = new Repository<Rider>();

        SchoolHorse schoolHorse = new SchoolHorse()
        {
            Name = "Queen",
            Age = 8,
            WeightKg = 550.00,
            BreedType = HorseBreedType.Horse,
            Level = ExperienceLevel.Beginner,
            MaxDailyLessons = 6
        };

        BoardingHorse boardingHorse = new BoardingHorse()
        {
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
            FullName = "Melike Orak",
            Age = 35,
            PhoneNumber = "05348923408",
            WeightKg = 70,
            Level = ExperienceLevel.Advanced
        };

        horseRepository.Add(schoolHorse);
        horseRepository.Add(boardingHorse);
        riderRepository.Add(rider);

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

        ConsoleHelper.WriteTitle("At Listesi");
        foreach (Horse h in horseRepository.GetAll())
        {
            Console.WriteLine(h.GetInfo());
        }

        ConsoleHelper.WriteTitle("Binici Listesi");
        foreach (Rider r in riderRepository.GetAll())
        {
            Console.WriteLine(r.GetInfo());
        }
        Horse? foundHorse = horseRepository.GetById(1);
        if (foundHorse is not null)
        {
            ConsoleHelper.WriteSuccess($"Bulundu: {foundHorse.Name}");
        }
        else
        {
            ConsoleHelper.WriteError("At bulunamadı.");
        }
        if (horseRepository.Remove(2))
        {
            ConsoleHelper.WriteSuccess("At silindi.");
        }
        else
        {
            ConsoleHelper.WriteError("Silinecek at bulunamadı.");
        }
        ConsoleHelper.WriteTitle("Silme Sonrası At Listesi");

        foreach (Horse h in horseRepository.GetAll())
        {
            Console.WriteLine(h.GetInfo());
        }


        Console.WriteLine(stall1.GetInfo());
        Console.WriteLine(stall2.GetInfo());

        // ConsoleHelper.WriteTitle("at ekleme");
        // int horseAge = InputHelper.ReadInt("Atın yaşı: ");
        // Console.WriteLine(horseAge);
        // string horseName = InputHelper.ReadString("Atın adı: ");
        // Console.WriteLine(horseName);
        // ConsoleHelper.WriteSuccess("At bilgileri alındı.");
    }
}
