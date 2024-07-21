using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthBankCategory;

public class HealthBankCategoryUpdateDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string? ImageId { get; set; }
}