using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Provinces;

public class ProvinceDto : IDto
{
    public int Id { get; set; }
    
    public string ProvinceName { get; set; }
}