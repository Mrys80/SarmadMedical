using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Common.Utilities.Security.Jwt;

public class AccessToken : IDto
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
}