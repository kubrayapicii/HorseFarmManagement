using HorseFarmManagement.Enums;

namespace HorseFarmManagement.Models;

public class Rider : Person
{
    public double WeightKg {get; set;}
    public ExperienceLevel Level {get; set;}
    public override string GetInfo()
    {
        return $"{base.GetInfo()} - Kilo: {WeightKg} - Seviye: {Level}";
    }
}
