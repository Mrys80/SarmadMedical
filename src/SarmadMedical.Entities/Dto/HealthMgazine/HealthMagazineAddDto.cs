using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthMgazine;

public class HealthMagazineAddDto : IDto
{
    public int ImageId { get; set; }
    
    public int HealthMagazineCategoryId { get; set; }

    public string Title { get; set; }
    
    public string Text { get; set; }
    
    public string Hashtags { get; set; }
    
    
}