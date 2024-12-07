using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Doctors;

public class DoctorsDto:IDto
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string? ImageId { get; set; }
    public string SpecialityTitle { get; set; }
    public double? Rate { get; set; }
    public int? CountOfVisit { get; set; }
    public int? CommentsCount { get; set; }
}