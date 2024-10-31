using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class OrderDetail : BaseEntity
{
    public required string OrderId { get; set; }
    public required string PlateNumber { get; set; }
    public required string DoctorFullname { get; set; }
    public required int OriginAddressId { get; set; }
    public required int DestinationAddressId { get; set; }
}