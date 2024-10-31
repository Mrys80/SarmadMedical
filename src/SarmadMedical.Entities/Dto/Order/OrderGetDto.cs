using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Entities.Dto.Order;

public class OrderGetDto:BaseGetDto
{
    public required int? ServiceTypeId { get; set; }
    public required int? ServiceCategoryId { get; set; }
}