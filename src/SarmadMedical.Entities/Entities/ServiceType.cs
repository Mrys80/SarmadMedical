using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class ServiceType:BaseEntity
{
    public required string Title { get; set; }
    public required bool HasSub { get; set; }

}