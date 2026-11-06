namespace HorseFarmManagement.Models;

public class BoardingHorse : Horse
{
    public string OwnerName { get; set; } = string.Empty;
    public decimal MonthlyFee { get; set; }
    public override string GetInfo()
    {
        return $"{base.GetInfo()} - Sahibi: {OwnerName} - Aylık ücret: {MonthlyFee:N2} TL";
    }
}
