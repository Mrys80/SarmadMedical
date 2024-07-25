using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HealthBank : BaseEntity
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public int CityId { get; set; }

    public int ProvinceId { get; set; }

    public int HealthBankCategoryId { get; set; }

    public string Address { get; set; }

    public string PhoneNumber { get; set; }

    public string Longitude { get; set; }

    public string latitude { get; set; }

    public string? ImageId { get; set; }
}