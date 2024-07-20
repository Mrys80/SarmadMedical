using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthBank;

public class HealthBankGetDto : BaseGetDto
{
    public string? Search { get; set; }
    
    public int? ProvinceId { get; set; }
    
    public int? CityId { get; set; }
    
    public int CategoryId { get; set; }
}