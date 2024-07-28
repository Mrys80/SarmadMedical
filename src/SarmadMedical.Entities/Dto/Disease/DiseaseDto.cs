using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Disease;

public class DiseaseDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
}