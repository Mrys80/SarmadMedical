using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Entities.Dto.ConsultingPlans;

namespace SarmadMedical.Entities.Dto.MedicalInfo;

public class MedicalInfoCompleteDto : IDto
{
    public int Id { get; set; }
    
    public string FullName { get; set; }
    public string ProfileImage { get; set; }

    
    public ConsultingPlansDto ConsultingPlans { get; set; }

    public string Province { get; set; }

    public string City { get; set; }

    public string Speciality { get; set; }
    
    public string? SpecialityType { get; set; }

    public string MedicalSystemCode { get; set; }

    public string Biography { get; set; }
    
    public string ClinicAddress { get; set; }

    public string? ClinicPhoneNumber { get; set; }

    public string? Instagram { get; set; }

    public string? ImageCilinic { get; set; }
}