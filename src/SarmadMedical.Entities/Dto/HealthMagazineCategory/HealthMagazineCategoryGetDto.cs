using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthMagazineCategory;

public class HealthMagazineCategoryGetDto: BaseGetDto
{
    public string? Search { get; set; }
}