using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Address : BaseEntity
{

    public int UserId { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? PostalCode { get; set; }

    public string? Text { get; set; }
}