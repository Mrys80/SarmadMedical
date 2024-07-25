using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Entities.Dto.ConsultingPlans;

namespace SarmadMedical.Entities.Dto.MedicalInfo;

public class MedicalInfoUpdateDto : IDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }

    public ConsultingPlansDto ConsultingPlans { get; set; }

    public int ProvinceId { get; set; }

    public int CityId { get; set; }

    public int SpecialityId { get; set; }
    
    public int? SpecialTypeId { get; set; }

    public string MedicalSystemCode { get; set; }

    public string? Biography { get; set; }

    public string ClinicAddress { get; set; }

    public string? ClinicPhoneNumber { get; set; }

    public string? Instagram { get; set; }

    public string? ImageCilinic { get; set; }
}