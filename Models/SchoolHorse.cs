namespace HorseFarmManagement.Models;

public class SchoolHorse : Horse
{
    public int MaxDailyLessons { get; set; }
    public override string GetInfo()
    {
        return $"{base.GetInfo()} - Günlük max ders: {MaxDailyLessons}";
    }
}
