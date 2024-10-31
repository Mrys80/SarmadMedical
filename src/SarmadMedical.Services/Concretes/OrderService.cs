using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Order;
using SarmadMedical.Services.Abstracts;
using Mapster;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto.Address;
using SarmadMedical.Entities.Entities;

namespace SarmadMedical.Services.Concretes;

public class OrderService(
    IRepository<Order> orderRepository,
    IRepository<OrderDetail> orderDetailRepository,
    IRepository<ServiceType> serviceTypeRepository,
    IRepository<ServiceCategory> serviceCategoryRepository,
    IRepository<Service> serviceRepository,
    IRepository<Address> addressRepository
)
    : IOrderService, IScopedDependency
{
    public async Task<IResult> SubmitOrder(CurrentUserDto currentUserDto, OrderAddDto orderAddDto,
        CancellationToken cancellationToken)
    {
        var order = orderAddDto.Adapt<Order>();
        order.RegDate = DateTime.Now;
        order.IsDeleted = false;
        order.RegUserId = currentUserDto.UserId;
        order.OrderCode = GenerateOrderCode();

        await orderRepository.AddAsync(order, cancellationToken);


        var orderDetails = new OrderDetail
        {
            OrderId = order.Id,
            OriginAddressId = orderAddDto.OriginAddressId,
            DestinationAddressId = orderAddDto.DestinationAddressId,
        };

        await orderDetailRepository.AddAsync(orderDetails, cancellationToken);


        return new SuccessResult(Messages.SuccessfullyDone);
    }

    public async Task<IListResult<List<OrderLightDto>>> MyOrders(CurrentUserDto currentUser, OrderGetDto orderGetDto,
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetListAsync(
            o => o.RegUserId == currentUser.UserId &&
                 (!orderGetDto.ServiceTypeId.HasValue || o.ServiceTypeId == orderGetDto.ServiceTypeId.Value) &&
                 (!orderGetDto.ServiceCategoryId.HasValue ||
                  o.ServiceCategoryId == orderGetDto.ServiceCategoryId.Value),
            cancellationToken: cancellationToken);

        var paginatedOrders = orders
            .Skip(orderGetDto.Offset)
            .Take(orderGetDto.Limit)
            .ToList();

        var orderDtos = (from order in paginatedOrders
            join serviceType in serviceTypeRepository.TableNoTracking on order.ServiceTypeId equals serviceType.Id
            join serviceCategory in serviceCategoryRepository.TableNoTracking on order.ServiceCategoryId equals
                serviceCategory.Id into sc
            from serviceCategory in sc.DefaultIfEmpty()
            join service in serviceRepository.TableNoTracking on order.ServiceId equals service.Id
            select new OrderLightDto
            {
                Id = order.Id,
                ServiceType = serviceType.Title,
                ServiceCategory = serviceCategory.Title,
                Service = service.Title,
                OrderCode = order.OrderCode,
                Price = order.Price
            }).ToList();


        return new SuccessListResult<List<OrderLightDto>>(orderDtos);
    }

    public async Task<IListResult<List<OrderLightDto>>> AllOrders(OrderGetDto orderGetDto,
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetListAsync(
            o => !o.IsDeleted &&
                 (!orderGetDto.ServiceTypeId.HasValue || o.ServiceTypeId == orderGetDto.ServiceTypeId.Value) &&
                 (!orderGetDto.ServiceCategoryId.HasValue ||
                  o.ServiceCategoryId == orderGetDto.ServiceCategoryId.Value),
            cancellationToken: cancellationToken);

        var paginatedOrders = orders
            .Skip(orderGetDto.Offset)
            .Take(orderGetDto.Limit)
            .ToList();

        var orderDtos = (from order in paginatedOrders
            join serviceType in serviceTypeRepository.TableNoTracking on order.ServiceTypeId equals serviceType.Id
            join serviceCategory in serviceCategoryRepository.TableNoTracking on order.ServiceCategoryId equals
                serviceCategory.Id into sc
            from serviceCategory in sc.DefaultIfEmpty()
            join service in serviceRepository.TableNoTracking on order.ServiceId equals service.Id
            select new OrderLightDto
            {
                Id = order.Id,
                ServiceType = serviceType.Title,
                ServiceCategory = serviceCategory.Title,
                Service = service.Title,
                OrderCode = order.OrderCode,
                Price = order.Price
            }).ToList();
        return new SuccessListResult<List<OrderLightDto>>(orderDtos);
    }


    public async Task<IResult> AddOrderDoer(int orderId, OrderDetailDto orderDetailDto,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(cancellationToken, orderId);

        if (order == null)
            return new ErrorResult(Messages.NotFound);

        var orderDetail = await orderDetailRepository.GetAsync(x => x.OrderId == orderId, cancellationToken);

        orderDetail.PlateNumber = orderDetailDto.PlateNumber;
        orderDetail.DoctorFullname = orderDetailDto.DoctorFullname;


        await orderRepository.UpdateAsync(order, cancellationToken);


        return new SuccessResult(Messages.SuccessfullyDone);
    }

    public async Task<IDataResult<OrderDetailDto>> OrderDetail(int id, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(cancellationToken, id);


        if (order == null)
            return new ErrorDataResult<OrderDetailDto>(Messages.NotFound);

        var orderDetail = await orderDetailRepository.GetAsync(x => x.OrderId == id, cancellationToken);
        if (orderDetail == null)
            return new ErrorDataResult<OrderDetailDto>(Messages.NotFound);

        var originAddress = orderDetail.OriginAddressId.HasValue
            ? await addressRepository.GetAsync(x => x.Id == orderDetail.OriginAddressId, cancellationToken)
            : null;
        var destinationAddress = orderDetail.DestinationAddressId.HasValue
            ? await addressRepository.GetAsync(x => x.Id == orderDetail.DestinationAddressId, cancellationToken)
            : null;

        var orderDetailDto = new OrderDetailDto
        {
            PlateNumber = orderDetail.PlateNumber,
            DoctorFullname = orderDetail.DoctorFullname,
            OriginAddress = new AddressDto
            {
                Id = originAddress.Id,
                latitude = originAddress.Latitude,
                Longitude = originAddress.Longitude,
                PostalCode = originAddress.PostalCode,
                Text = originAddress.Text
            },
            DestinationAddress = new AddressDto
            {
                Id = destinationAddress.Id,
                latitude = destinationAddress.Latitude,
                Longitude = destinationAddress.Longitude,
                PostalCode = destinationAddress.PostalCode,
                Text = destinationAddress.Text
            },
        };

        return new SuccessDataResult<OrderDetailDto>(orderDetailDto);
    }

    private static string GenerateOrderCode()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var randomString = Guid.NewGuid().ToString("N")[..6];
        return $"ORD-{timestamp}-{randomString}";
    }
}