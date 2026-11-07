using System;

namespace HorseFarmManagement.Models;

public class Stall : BaseEntity
{
    public string StallNumber { get; set; } = string.Empty;
    public Horse? CurrentHorse { get; set; }
    public bool IsOccupied { get { return CurrentHorse != null; } }
    public string GetInfo()
    {
        if (CurrentHorse != null)
        {
            return $"Boks: {StallNumber} - Dolu - At: {CurrentHorse.Name}";
        }
        else
        {
            return $"Boks: {StallNumber} - Boş";
        }

    }

}
