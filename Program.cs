using HorseFarmManagement.Models;
using HorseFarmManagement.Enums;
using HorseFarmManagement.Helpers;
using HorseFarmManagement.Repositories;
using HorseFarmManagement.Menus;
using HorseFarmManagement.Services;

namespace HorseFarmManagement;


class Program
{
    static void Main(string[] args)
    {
        Repository<Horse> horseRepository = new Repository<Horse>();
        Repository<Rider> riderRepository = new Repository<Rider>();
        MatchingService matchingService = new MatchingService();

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

        HorseMenu horseMenu = new HorseMenu(horseRepository);
        RiderMenu riderMenu = new RiderMenu(riderRepository);

        SuitabilityMenu suitabilityMenu = new SuitabilityMenu(horseRepository, riderRepository, matchingService);

        while (true)
        {
            ConsoleHelper.WriteTitle("KARABEY AT ÇİFTLİĞİ");
            Console.WriteLine("1 - At işlemleri ");
            Console.WriteLine("2 - Binici İşlemleri ");
            Console.WriteLine("3 - Uygunluk Kontrolü ");
            Console.WriteLine("0 - Çıkış ");
            int choice = InputHelper.ReadInt("Seçiminiz: ");

            switch (choice)
            {
                case 1:
                    horseMenu.Show();
                    break;

                case 2:
                    riderMenu.Show();
                    break;

                case 3:
                    suitabilityMenu.Show();
                    break;

                case 0:
                    ConsoleHelper.WriteSuccess("Görüşmek üzere!");
                    return;

                default:
                    ConsoleHelper.WriteError("Geçersiz seçim!");
                    break;

            }
            Console.WriteLine();
        }
    }




}

