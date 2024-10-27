using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class OrderDetail : BaseEntity
{
    public required string OrderId { get; set; }
    public required int ServiceTypeId { get; set; }
    public required int? ServiceCategoryId { get; set; }
    public required int ServiceId { get; set; }
}