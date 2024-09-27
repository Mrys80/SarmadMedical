using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HealthMagazine : BaseEntity
{
    
    public int HealthMagazineCategoryId { get; set; }
    
    public string? ImageId { get; set; }
    
    public required string Title { get; set; }
    
    public required string Text { get; set; }
    
    public required string Hashtags { get; set; }
}