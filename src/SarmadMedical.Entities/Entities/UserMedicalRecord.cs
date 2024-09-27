using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class UserMedicalRecord : BaseEntity
{
    
    public int UserId { get; set; }
    
    public string? FoodAllergyId { get; set; }
    
    public string? DrugAllergyId { get; set; }
    
    public string? DiseaseId { get; set; }
    
}