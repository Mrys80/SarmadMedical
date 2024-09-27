using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class ExperimentCategory:BaseEntity
{
    public required string Title { get; set; }
    public string? Image { get; set; }

}