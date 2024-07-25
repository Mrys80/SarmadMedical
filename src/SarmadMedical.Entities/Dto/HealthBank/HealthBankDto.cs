using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthBank;

public class HealthBankDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string Address { get; set; }
    
    public string? ImageId { get; set; }
}