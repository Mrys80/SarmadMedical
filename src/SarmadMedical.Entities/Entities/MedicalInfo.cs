using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class MedicalInfo : BaseEntity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ConsultingPlansId { get; set; }

    public int ProvinceId { get; set; }

    public int CityId { get; set; }

    public int SpecialityId { get; set; }
    
    public int? SpecialityTypeId { get; set; }

    public string MedicalSystemCode { get; set; }

    public string? Biography { get; set; }

    public string ClinicAddress { get; set; }

    public string ClinicPhoneNumber { get; set; }

    public string? Instagram { get; set; }

    public string? ImageCilinic { get; set; }
}