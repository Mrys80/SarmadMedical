using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Auth;

public class OtpDto:IDto
{
    public string PhoneNumber { get; set; }
    public string Code { get; set; }
}