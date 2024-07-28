using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Entities.Dto.Disease;
using SarmadMedical.Entities.Dto.DrugAllergy;
using SarmadMedical.Entities.Dto.FoodAllergy;

namespace SarmadMedical.Entities.Dto.UserMedicalRecord;

public class UserMedicalRecordDto : IDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public List<FoodAllergyDto>? FoodAllergies { get; set; }
        
    public List<DrugAllergyDto>? DrugAllergies { get; set; }
    
    public List<DiseaseDto>? Diseasese { get; set; }
}