using HorseFarmManagement.Enums;

namespace HorseFarmManagement.Models;

public abstract class Horse : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double WeightKg { get; set; }
    public HorseBreedType BreedType { get; set; }
    public ExperienceLevel Level { get; set; }
}
