namespace HorseFarmManagement.Models;

public class BoardingHorse : Horse
{
    public string OwnerName { get; set; } = string.Empty;
    public decimal MonthlyFee { get; set; }
}
