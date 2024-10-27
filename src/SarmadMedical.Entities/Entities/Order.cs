using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Order:BaseEntity
{
    public required string OrderCode { get; set; }
    public required int UserId { get; set; }
    public required int AddressId { get; set; }
    public required string Price { get; set; }
    
}