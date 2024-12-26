using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Slider : BaseEntity
{
    public required string ImageId { get; set; }
    public required int RowNum { get; set; }
}