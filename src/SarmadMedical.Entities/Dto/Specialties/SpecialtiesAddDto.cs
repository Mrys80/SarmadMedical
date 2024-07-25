using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Specialties;

public class SpecialtiesAddDto : IDto
{
    public string? ImageId { get; set; }

    public string Title { get; set; }
}