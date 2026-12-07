using HorseFarmManagement.Helpers;
using HorseFarmManagement.Models;
using HorseFarmManagement.Repositories;
using HorseFarmManagement.Services;

namespace HorseFarmManagement.Menus;

public class SuitabilityMenu
{
    private readonly Repository<Horse> _horseRepository;
    private readonly Repository<Rider> _riderRepository;
    private readonly MatchingService _matchingService;

    public SuitabilityMenu(Repository<Horse> horseRepository, Repository<Rider> riderRepository, MatchingService matchingService)
    {
        _horseRepository = horseRepository;
        _riderRepository = riderRepository;
        _matchingService = matchingService;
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
