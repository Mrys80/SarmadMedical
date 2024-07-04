using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class UsersSmsAuth:BaseEntity
{
    public int UserId { get; set; }
    public string SmsCode { get; set; }
}