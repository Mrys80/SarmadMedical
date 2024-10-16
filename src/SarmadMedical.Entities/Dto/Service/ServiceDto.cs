using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Service;

public class ServiceDto:IDto
{
    public required int Id { get; set; }
    public required string Title { get; set; }
    public required string Price { get; set; }
    public required string Description { get; set; }
}