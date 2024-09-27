using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class MedicalInfo : BaseEntity
{

    public int UserId { get; set; }

    public int ConsultingPlansId { get; set; }

    public int ProvinceId { get; set; }

    public int CityId { get; set; }

    public int SpecialityId { get; set; }
    
    public int? SpecialityTypeId { get; set; }

    public required string MedicalSystemCode { get; set; }

    public string? Biography { get; set; }

    public required string ClinicAddress { get; set; }

    public required string ClinicPhoneNumber { get; set; }

    public string? Instagram { get; set; }

    public string? ImageClinic { get; set; }
}