using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class ServiceCategory : BaseEntity
{
    public required string Title { get; set; }
    public required int ServiceTypeId { get; set; }
    public required string Description { get; set; }
    public required string Image { get; set; }
}