using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.HomeCareCategory;

public class HomeCareCategoryDto : IDto
{
    public int Id { get; set; }
    
    public string Title { get; set; }
}