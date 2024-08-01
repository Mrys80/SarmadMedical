using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Address;

public class AddressDto : IDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public string? latitude { get; set; }
    
    public string? Longitude { get; set; }
    
    public string? PostalCode { get; set; }

    public string? Text { get; set; }
}