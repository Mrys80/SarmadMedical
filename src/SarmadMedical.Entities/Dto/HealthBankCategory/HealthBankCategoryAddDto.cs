using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthBankCategory;

public class HealthBankCategoryAddDto : IDto
{
    public string Title { get; set; }
    
    public string? ImageId { get; set; }
}