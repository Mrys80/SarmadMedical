using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.ServiceCategory;

public class ServiceCategoryDto : IDto
{
    public required int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Image { get; set; }
}