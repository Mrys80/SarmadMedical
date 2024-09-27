using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Specialties : BaseEntity
{
    
    public required string ImageId { get; set; }

    public required string Title { get; set; }
}