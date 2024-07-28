using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.UserMedicalRecord;

public class UserMedicalRecordAddDto : IDto
{
    public int UserId { get; set; }
    
    public string? FoodAllergyId { get; set; }
    
    public string? DrugAllergyId { get; set; }
    
    public string? DiseaseId { get; set; }
}