using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthMgazine;

public class HealthMagazineGetDto : BaseGetDto
{
    public int CategoryId { get; set; }
    public string? Search { get; set; }
}