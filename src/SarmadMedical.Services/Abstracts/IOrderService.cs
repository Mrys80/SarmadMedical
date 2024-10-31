using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Order;

namespace SarmadMedical.Services.Abstracts;

public interface IOrderService
{
    Task<IResult> SubmitOrder(CurrentUserDto currentUserDto, OrderAddDto orderAddDto,
        CancellationToken cancellationToken);

    Task<IList<OrderLightDto>> MyOrders(OrderGetDto orderGetDto, OrderAddDto orderAddDto,
        CancellationToken cancellationToken);

    Task<IList<OrderLightDto>> AllOrders(OrderGetDto orderGetDto, CancellationToken cancellationToken);

    Task<IList<OrderLightDto>> AddOrderDoer(OrderGetDto orderGetDto, CancellationToken cancellationToken);
}