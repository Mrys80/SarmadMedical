using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Order;

public class OrderAddDto:IDto
{
    public required string Price { get; set; }
    public required int ServiceTypeId { get; set; }
    public required int? ServiceCategoryId { get; set; }
    public required int ServiceId { get; set; }
    public required int? OriginAddressId { get; set; }
    public required int? DestinationAddressId { get; set; }
}