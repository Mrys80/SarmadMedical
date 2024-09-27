using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class ExperimentPackage : BaseEntity
{
    public required int ExperimentId { get; set; }
    public required string Title { get; set; }
    public required string Price { get; set; }
    public required string Description { get; set; }
}