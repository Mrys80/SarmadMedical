using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HealthMagazine : BaseEntity
{
    public int Id { get; set; }
    
    public int HealthMagazineCategoryId { get; set; }
    
    public string? ImageId { get; set; }
    
    public string Title { get; set; }
    
    public string Text { get; set; }
    
    public string Hashtags { get; set; }
}