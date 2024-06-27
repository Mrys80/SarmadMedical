using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto;

public class BaseGetDto:IDto
{
    public int Offset { get; set; }
    public int Limit { get; set; }
}