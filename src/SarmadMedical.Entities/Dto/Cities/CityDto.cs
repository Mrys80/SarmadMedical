using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Cities;

public class CityDto : IDto
{
    public int Id { get; set; }
    
    public string CityName { get; set; }
}