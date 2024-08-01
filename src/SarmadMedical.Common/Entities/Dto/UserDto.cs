using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Common.Entities.Dto;

public class UserDto : IDto
{
    public int Id { get; set; }
    
    public string Username { get; set; }
    
    public string? FirstName { get; set; }
    
    public string? LastName { get; set; }
    
    public string? FatherName { get; set; }
    
    public string? NationalCode { get; set; }
    
    public string PhoneNumber { get; set; }
    
    public int ProvinceId { get; set; }

    public int CityId { get; set; }
    
    public string? Gender { get; set; }
    
    public string? BirthDate { get; set; }
    
    public string? Credit { get; set; }
    
    public string? Email { get; set; }
    
    public bool IsDeaf { get; set; }
    
    public bool IsVisuallyImpaired { get; set; }
    
    public string? ImageProfileId { get; set; }

    public int? CardNumber { get; set; }
}