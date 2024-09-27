using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HealthBankCategory : BaseEntity
{
    
    public required string Title { get; set; }
    
    public string? ImageId { get; set; }
}