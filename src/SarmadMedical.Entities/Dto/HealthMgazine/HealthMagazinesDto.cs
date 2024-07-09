using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HealthMgazine;

public class HealthMagazinesDto : IDto
{
    public int Id { get; set; }
    
    public int ImageId { get; set; }
    
    public string Title { get; set; }
}