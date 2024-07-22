using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Specialties : BaseEntity
{
    public int Id { get; set; }
    
    public string ImageId { get; set; }

    public string Title { get; set; }
}