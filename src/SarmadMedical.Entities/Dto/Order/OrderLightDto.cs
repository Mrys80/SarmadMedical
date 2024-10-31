using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Order;

public class OrderLightDto : IDto
{
    
    public required int Id { get; set; }
    public required string ServiceType { get; set; }
    public required string ServiceCategory { get; set; }
    public required string Service { get; set; }
    public required string OrderCode { get; set; }
    public required string Price { get; set; }
}