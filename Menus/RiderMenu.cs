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
        while(true)
        {
            ConsoleHelper.WriteTitle("Binici İşlemleri");
            Console.WriteLine("1 - Binicileri Listele");
            Console.WriteLine("2 - Binici Ekle");
            Console.WriteLine("3 - Binici Ara");
            Console.WriteLine("4 - Binici Sil");
            Console.WriteLine("0 - Ana Menüye Dön");
            int choice = InputHelper.ReadInt("Seçiminiz: ");
        }
    }
}
