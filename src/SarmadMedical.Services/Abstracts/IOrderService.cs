using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Order;

namespace SarmadMedical.Services.Abstracts;

public interface IOrderService
{
    Task<IResult> SubmitOrder(CurrentUserDto currentUserDto, OrderAddDto orderAddDto,
        CancellationToken cancellationToken);

    Task<IListResult<List<OrderLightDto>>> MyOrders(CurrentUserDto currentUser, OrderGetDto orderGetDto,
        CancellationToken cancellationToken);

    Task<IListResult<List<OrderLightDto>>> AllOrders(OrderGetDto orderGetDto,
        CancellationToken cancellationToken);

    Task<IResult> AddOrderDoer(int orderId,OrderDetailDto orderDetailDto, CancellationToken cancellationToken);

    Task<IDataResult<OrderDetailDto>> OrderDetail(int id, CancellationToken cancellationToken);
}