using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Service;

public class ServiceAddUpdateDto : IDto
{
    public required string Title { get; set; }
    public required string Price { get; set; }
    public required string Description { get; set; }
    public int? ServiceCategoryId { get; set; }
    public int ServiceTypeId { get; set; }
}