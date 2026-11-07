namespace HorseFarmManagement.Models;

public abstract class Person : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    
    public virtual string GetInfo()
    {
        return $"{Id} - Ad Soyad: {FullName} - Yaş: {Age} - Telefon: {PhoneNumber}";
    }
}
