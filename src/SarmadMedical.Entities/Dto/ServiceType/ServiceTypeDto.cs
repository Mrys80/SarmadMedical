using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.ServiceType;

public class ServiceTypeDto:IDto
{
    public required int Id { get; set; }
    public required string Title { get; set; }
    public required bool HasSub { get; set; }
}