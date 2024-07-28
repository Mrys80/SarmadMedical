using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.UserMedicalRecord;

public class UserMedicalRecordUpdateDto : IDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public string? FoodAllergyId { get; set; }
    
    public string? DrugAllergyId { get; set; }
    
    public string? DiseaseId { get; set; }
}