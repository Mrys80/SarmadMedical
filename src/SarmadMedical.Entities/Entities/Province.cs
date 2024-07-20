using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Province : BaseEntity
{
    public int Id { get; set; }
    
    public string ProvinceName { get; set; }
}