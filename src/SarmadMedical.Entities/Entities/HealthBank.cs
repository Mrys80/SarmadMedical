using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class HealthBank : BaseEntity
{
    public required string Title { get; set; }

    public string Description { get; set; }

    public int CityId { get; set; }

    public int ProvinceId { get; set; }

    public int HealthBankCategoryId { get; set; }

    public required string Address { get; set; }

    public required string PhoneNumber { get; set; }

    public required string Longitude { get; set; }

    public required string Latitude { get; set; }

    public string? ImageId { get; set; }
}