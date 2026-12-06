using HorseFarmManagement.Enums;
using HorseFarmManagement.Helpers;
using HorseFarmManagement.Models;
using HorseFarmManagement.Repositories;

namespace HorseFarmManagement.Menus;

public class RiderMenu
{
    private readonly Repository<Rider> _riderRepository;
    public RiderMenu(Repository<Rider> riderRepository)
    {
        _riderRepository = riderRepository;
    }
    public void Show()
    {
        while (true)
        {
            ConsoleHelper.WriteTitle("Binici İşlemleri");
            Console.WriteLine("1 - Binicileri Listele");
            Console.WriteLine("2 - Binici Ekle");
            Console.WriteLine("3 - Binici Ara");
            Console.WriteLine("4 - Binici Sil");
            Console.WriteLine("0 - Ana Menüye Dön");
            int choice = InputHelper.ReadInt("Seçiminiz: ");

            switch (choice)
            {
                case 1:
                    List<Rider> riders = _riderRepository.GetAll();
                    if (riders.Count == 0)
                    {
                        ConsoleHelper.WriteError("Kayıtlı binici bulunamadı.");
                    }
                    else
                    {
                        foreach (Rider rider in riders)
                        {
                            Console.WriteLine(rider.GetInfo());
                        }
                    }
                    break;

                case 2:
                    string fullName = InputHelper.ReadString("Ad Soyad: ");
                    int age = InputHelper.ReadInt("Yaşı: ", 5, 90);
                    double weight = InputHelper.ReadDouble("Kilosu: ");
                    string phoneNumber = InputHelper.ReadString("Telefon: ");
                    int levelChoice = InputHelper.ReadInt("1 - Beginner, 2 - Intermediate, 3 - Advanced: ", 1, 3);
                    ExperienceLevel level = (ExperienceLevel)(levelChoice - 1);
                    Rider newRider = new Rider
                    {
                        FullName = fullName,
                        Age = age,
                        PhoneNumber = phoneNumber,
                        WeightKg = weight,
                        Level = level
                    };
                    _riderRepository.Add(newRider);
                    ConsoleHelper.WriteSuccess("Binici başarıyla eklendi.");
                    break;

                case 3:
                    int id = InputHelper.ReadInt("Aranacak binicinin Id'si: ");
                    Rider? foundRider = _riderRepository.GetById(id);
                    if (foundRider is not null)
                    {
                        Console.WriteLine(foundRider.GetInfo());
                    }
                    else
                    {
                        ConsoleHelper.WriteError("Bu Id'ye sahip bir binici bulunamadı.");
                    }
                    break;

                case 4:
                    int deleteId = InputHelper.ReadInt("Silinecek binicinin Id'si: ");
                    if (_riderRepository.Remove(deleteId))
                    {
                        ConsoleHelper.WriteSuccess("Binici silindi.");
                    }
                    else
                    {
                        ConsoleHelper.WriteError("Bu Id'ye sahip bir binici bulunamadı.");
                    }
                    break;

                case 0:
                    return;

                default:
                    ConsoleHelper.WriteError("Geçersiz seçim.");
                    break;


            }
        }
    }
}
