using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthMgazine;

public class HealthMagazineDto : IDto
{
    public int Id { get; set; }
    
    public string? ImageId { get; set; }
    
    public string Title { get; set; }
    
    public string Text { get; set; }
}