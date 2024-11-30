using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthBank;

public class HealthBankCategorySummaryDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string? ImageId { get; set; }
    
    public int Count { get; set; }
}
