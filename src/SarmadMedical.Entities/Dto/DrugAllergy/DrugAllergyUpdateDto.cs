using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.DrugAllergy;

public class DrugAllergyUpdateDto : IDto
{
    public int Id { get; set; }
    
    public string Tilte { get; set; }
}