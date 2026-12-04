
using HorseFarmManagement.Models;
using HorseFarmManagement.Repositories;
using HorseFarmManagement.Helpers;
using HorseFarmManagement.Enums;


namespace HorseFarmManagement.Menus;

public class HorseMenu
{
    private readonly Repository<Horse> _horseRepository;
    public HorseMenu(Repository<Horse> horseRepository)
    {
        _horseRepository = horseRepository;
    }
    public void Show()
    {
        while (true)
        {
            ConsoleHelper.WriteTitle("At işlemleri ");
            Console.WriteLine("Seçenekler: ");
            Console.WriteLine("1 - Atları Listele ");
            Console.WriteLine("2 - At ekle ");
            Console.WriteLine("3 - At ara ");
            Console.WriteLine("4 - At sil ");
            Console.WriteLine("0 - Ana menüye dön ");
            int choice = InputHelper.ReadInt("Seçiminiz: ");

            switch (choice)
            {
                case 1:
                    List<Horse> horses = _horseRepository.GetAll();
                    if (horses.Count == 0)
                    {
                        ConsoleHelper.WriteError("Kayıtlı at bulunamadı.");
                    }
                    else
                    {
                        foreach (Horse horse in horses)
                        {
                            Console.WriteLine(horse.GetInfo());
                        }
                    }
                    break;

                case 2:
                    int horseType = InputHelper.ReadInt("1 - Okul Atı , 2 - Pansiyon Atı : ", 1, 2);
                    string name = InputHelper.ReadString("Atın Adı: ");
                    int age = InputHelper.ReadInt("Atın Yaşı: ", 0, 40);
                    double weight = InputHelper.ReadDouble("Atın kilosu: ");
                    int breedChoice = InputHelper.ReadInt("1 - At, 2 - Pony: ", 1, 2);
                    int levelChoice = InputHelper.ReadInt("1 - Beginner, 2 - Intermediate, 3 Advanced: ", 1, 3);
                    HorseBreedType breed = (HorseBreedType)(breedChoice - 1);
                    ExperienceLevel level = (ExperienceLevel)(levelChoice - 1);

                    if (horseType == 1)
                    {
                        int maxLessons = InputHelper.ReadInt("Günlük maksimum ders sayısı : ", 1, 10);
                        SchoolHorse schoolHorse = new SchoolHorse
                        {
                            Name = name,
                            Age = age,
                            WeightKg = weight,
                            BreedType = breed,
                            Level = level,
                            MaxDailyLessons = maxLessons
                        };
                        _horseRepository.Add(schoolHorse);

                    }
                    else
                    {
                        string ownerName = InputHelper.ReadString("Sahibinin adı: ");
                        decimal monthlyFee = InputHelper.ReadDecimal("Aylık ücret: ");
                        BoardingHorse boardingHorse = new BoardingHorse
                        {
                            Name = name,
                            Age = age,
                            WeightKg = weight,
                            BreedType = breed,
                            Level = level,
                            OwnerName = ownerName,
                            MonthlyFee = monthlyFee

                        };
                        _horseRepository.Add(boardingHorse);
                    }
                    ConsoleHelper.WriteSuccess("At başarıyla eklendi.");

                    break;

                case 3:
                    int id = InputHelper.ReadInt("Aranacak atın Id'si: ");
                    Horse? foundHorse = _horseRepository.GetById(id);
                    if(foundHorse is not null)
                    {
                        Console.WriteLine(foundHorse.GetInfo());
                    }
                    else
                    {
                        ConsoleHelper.WriteError("Bu Id'ye sahip bir at bulunamadı.");
                    }
                    break;

                case 4: 
                    int deleteId = InputHelper.ReadInt("Silinecek atın Id'si: ");
                    if(_horseRepository.Remove(deleteId))
                    {
                        ConsoleHelper.WriteSuccess("At silindi.");
                    }
                    else
                    {
                        ConsoleHelper.WriteError("Bu Id'ye sahip at bulunamadı.");
                    }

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
