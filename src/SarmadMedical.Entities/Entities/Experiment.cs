using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Experiment:BaseEntity
{
    public required int ExperimentCategoryId { get; set; }
    public required string Title { get; set; }
    public string? Image { get; set; }

}