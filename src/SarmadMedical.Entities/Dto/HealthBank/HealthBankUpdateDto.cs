using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthBank;

public class HealthBankUpdateDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string Description { get; set; }
    public int HealthBankCategoryId { get; set; }
    
    public string Address { get; set; }
    
    public string PhoneNumber { get; set; }
    
    public string Longitude { get; set; }
    
    public string latitude { get; set; }
    
    public string? ImageId { get; set; }
}