using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Order : BaseEntity
{
    public required string OrderCode { get; set; }
    public required string Price { get; set; }
    public required int ServiceTypeId { get; set; }
    public required int? ServiceCategoryId { get; set; }
    public required int ServiceId { get; set; }
}