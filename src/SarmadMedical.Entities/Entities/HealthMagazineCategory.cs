using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HealthMagazineCategory:BaseEntity
{
    
    public required string Title { get; set; }
    
    public string? ImageId { get; set; }
}