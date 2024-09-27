using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class NursingCategory : BaseEntity
{
    public required string Title { get; set; }
    public string? Image { get; set; }
}