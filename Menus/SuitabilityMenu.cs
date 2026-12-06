using HorseFarmManagement.Helpers;
using HorseFarmManagement.Models;
using HorseFarmManagement.Repositories;

namespace HorseFarmManagement.Menus;

public class SuitabilityMenu
{
    private readonly Repository<Horse> _horseRepository;
    private readonly Repository<Rider> _riderRepository;
    public SuitabilityMenu(Repository<Horse> horseRepository, Repository<Rider> riderRepository)
    {
        _horseRepository = horseRepository;
        _riderRepository = riderRepository;
    }
    public void Show()
    {
        while(true)
        {
            ConsoleHelper.WriteTitle("Uygunluk Kontrolü");
            Console.WriteLine("1 - Binici ve atı kontrol et");
            Console.WriteLine("2 - Biniciye uygun atları listele");
            Console.WriteLine("0 - Ana menüye dön");
            int choice = InputHelper.ReadInt("Seçiminiz: ");

            switch(choice)
            {
                case 1:

                break;

                case 2:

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
