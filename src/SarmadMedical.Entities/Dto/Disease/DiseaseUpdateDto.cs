using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Disease;

public class DiseaseUpdateDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
}