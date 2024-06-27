namespace SarmadMedical.Common.Entities.Entities;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Password { get; set; }
    public string Salt { get; set; }
    public string NationalCode { get; set; }
    public string PhoneNumber { get; set; }
    public string? ShabaNumber { get; set; }
    public string? WifeNationalCode { get; set; }
    public int? RoleId { get; set; }
}