using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.FoodAllergy;

public class FoodAllergyUpdateDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
}