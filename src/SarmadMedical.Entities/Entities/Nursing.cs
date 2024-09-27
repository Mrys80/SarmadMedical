using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Nursing : BaseEntity
{
    
    public required int NursingCategoryId { get; set; }
    public required string Title { get; set; }
    public string? Image { get; set; }
}