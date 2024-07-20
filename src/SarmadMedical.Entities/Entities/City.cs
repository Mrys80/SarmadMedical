using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class City : BaseEntity
{
    public int Id { get; set; }
    
    public string CityName { get; set; }
    
    public int ProvinceId { get; set; }
}