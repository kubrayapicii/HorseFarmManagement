using HorseFarmManagement.Models;

namespace HorseFarmManagement.Services;

public class MatchingService
{
    public bool IsWeightSuitable(Rider rider, Horse horse)
    {
        return rider.WeightKg <= horse.WeightKg*0.2;
    }
    public bool IsLevelSuitable(Rider rider, Horse horse)
    {
        return rider.Level >= horse.Level;
    }
}
