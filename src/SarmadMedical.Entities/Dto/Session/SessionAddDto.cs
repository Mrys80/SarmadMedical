using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Session;


public class SessionAddDto : IDto
{
    public int RegUserId { get; set; }
}