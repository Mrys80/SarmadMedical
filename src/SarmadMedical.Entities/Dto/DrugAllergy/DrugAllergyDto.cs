using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.DrugAllergy;

public class DrugAllergyDto : IDto
{
    public int Id { get; set; }
    
    public string Tilte { get; set; }
}