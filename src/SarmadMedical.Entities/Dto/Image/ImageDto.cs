using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Image;

public class ImageDto:IDto
{
    public byte[] Image { get; set; }
}