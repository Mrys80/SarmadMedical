using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.ServiceType;

public class ServiceTypeAddUpdateDto:IDto
{
    public required string Title { get; set; }
    public required bool HasSub { get; set; }
}