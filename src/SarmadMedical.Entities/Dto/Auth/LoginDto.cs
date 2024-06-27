using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Auth;

public class LoginDto : IDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}