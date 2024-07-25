using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthMagazineCategory;

public class HealthMagazineCategoryAddDto : IDto
{
    public string Title { get; set; }
    
    public string? ImageId { get; set; }
}