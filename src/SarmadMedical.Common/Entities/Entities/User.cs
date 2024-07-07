namespace SarmadMedical.Common.Entities.Entities;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    
    public string? NationalCode { get; set; }
    public string PhoneNumber { get; set; }
    
    public string? Gender { get; set; }
    
    public string? BirthDate { get; set; }
    
    public string? Credit { get; set; }
    
    public string? FcmToken { get; set; }
}