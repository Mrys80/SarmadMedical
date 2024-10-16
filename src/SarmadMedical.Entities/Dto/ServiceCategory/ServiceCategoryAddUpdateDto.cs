using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.ServiceCategory;

public class ServiceCategoryAddUpdateDto : IDto
{
    public required string Title { get; set; }
    public required int ServiceTypeId { get; set; }
    public required string Description { get; set; }
    public required string Image { get; set; }
}