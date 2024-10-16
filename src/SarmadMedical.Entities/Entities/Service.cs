using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Service : BaseEntity
{
    public required string Title { get; set; }
    public required string Price { get; set; }
    public required string Description { get; set; }
    public int? ServiceCategoryId { get; set; }
    public int ServiceTypeId { get; set; }
}