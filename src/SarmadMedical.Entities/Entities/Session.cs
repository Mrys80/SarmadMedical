using SarmadMedical.Common.Entities.Entities;

namespace SarmadMedical.Entities.Entities;

public class Session : BaseEntity<Guid>
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}