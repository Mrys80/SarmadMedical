using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Slider;

public class SliderAddDto:IDto
{
    public required string ImageId { get; set; }
    public required int RowNum { get; set; }
}