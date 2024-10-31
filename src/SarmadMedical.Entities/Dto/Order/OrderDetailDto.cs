using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Entities.Dto.Address;

namespace SarmadMedical.Entities.Dto.Order;

public class OrderDetailDto : IDto
{
    public string? PlateNumber { get; set; }
    public string? DoctorFullname { get; set; }
    public AddressDto? OriginAddress { get; set; }
    public AddressDto? DestinationAddress { get; set; }
}