using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Common.Entities.Dto;

public class UserLiteDto : IDto
{
    public int Id { get; set; }
    
    public string? FirstName { get; set; }
    
    public string? LastName { get; set; }
    
    public string? NationalCode { get; set; }
    
    public string PhoneNumber { get; set; }
}