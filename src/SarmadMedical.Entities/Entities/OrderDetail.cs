using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class OrderDetail : BaseEntity
{
    public required int OrderId { get; set; }
    public string? PlateNumber { get; set; }
    public string? DoctorFullname { get; set; }
    public int? OriginAddressId { get; set; }
    public int? DestinationAddressId { get; set; }
}