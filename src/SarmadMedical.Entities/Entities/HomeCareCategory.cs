using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HomeCareCategory : BaseEntity
{
    public int Id { get; set; }
    
    public string Title { get; set; }
}