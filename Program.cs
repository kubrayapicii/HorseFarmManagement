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

        while(true)
        {
            ConsoleHelper.WriteTitle("KARABEY AT ÇİFTLİĞİ");
            Console.WriteLine("1 - At işlemleri ");
            Console.WriteLine("2 - Binici İşlemleri ");
            Console.WriteLine("0 - Çıkış ");
            int choice = InputHelper.ReadInt("Seçiminiz: ");

            switch(choice)
            {
                case 1: 
                    ShowHorseMenu(horseRepository);
                break;

                case 2:
                    ConsoleHelper.WriteSuccess("Binici işlemleri yakında!");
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
    static void ShowHorseMenu(Repository<Horse> horseRepository)
    {
        while(true)
        {
            ConsoleHelper.WriteTitle("At işlemleri ");
            Console.WriteLine("Seçenekler: ");
            Console.WriteLine("1 - Atları Listele ");
            Console.WriteLine("2 - At ekle ");
            Console.WriteLine("3 - At ara ");
            Console.WriteLine("4 - At sil ");
            Console.WriteLine("0 - Ana menüye dön ");
            int choice = InputHelper.ReadInt("Seçiminiz: ");

            switch(choice)
            {
                case 1:
                    ConsoleHelper.WriteSuccess("Listeleme yakında!");
                    List<Horse> horses = horseRepository.GetAll();
                break;
                
                case 2:
                    int horseType = InputHelper.ReadInt("1 - Okul Atı, 2 - Pansiyon Atı", 1,2);
                break;

                case 3:
                    ConsoleHelper.WriteSuccess("Arama yakında!");
                break;

                case 4:
                    ConsoleHelper.WriteSuccess("Silme yakında!");
                break;

                case 0:
                    return;

                default:
                    ConsoleHelper.WriteError("Geçersiz seçim!");
                break;
            }

        }

    } 

}  

       