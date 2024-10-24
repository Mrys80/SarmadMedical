using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Service;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class ServiceService(IRepository<Service> serviceRepository) : IServiceService, IScopedDependency
{
    public async Task<DataResult<ServiceDto>> AddService(ServiceAddUpdateDto addUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var service = new Service
        {
            Title = addUpdateDto.Title,
            Description = addUpdateDto.Description,
            ServiceCategoryId = addUpdateDto.ServiceCategoryId,
            ServiceTypeId = addUpdateDto.ServiceTypeId,
            Price = addUpdateDto.Price,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };

        await serviceRepository.AddAsync(service, cancellationToken);

        var serviceDto = service.Adapt<ServiceDto>();

        return new SuccessDataResult<ServiceDto>(serviceDto);
    }

    public async Task<DataResult<ServiceDto>> UpdateService(int id,ServiceAddUpdateDto addUpdateDto,
        CancellationToken cancellationToken)
    {
        var service = await serviceRepository.GetAsync(
            s => s.Id == id && s.IsDeleted == false,
            cancellationToken);

        if (service == null)
        {
            return new ErrorDataResult<ServiceDto>(Messages.NotFound);
        }

        service.Title = addUpdateDto.Title;
        service.Description = addUpdateDto.Description;
        service.ServiceCategoryId = addUpdateDto.ServiceCategoryId;
        service.ServiceTypeId = addUpdateDto.ServiceTypeId;
        service.Price = addUpdateDto.Price;

        await serviceRepository.UpdateAsync(service, cancellationToken);

        var serviceDto = service.Adapt<ServiceDto>();

        return new SuccessDataResult<ServiceDto>(serviceDto);
    }

    public async Task<ListResult<List<ServiceDto>>> GetAllService(int? categoryId,int serviceTypeId,
        CancellationToken cancellationToken)
    {
        var services = await serviceRepository.GetListAsync(
            s => s.ServiceTypeId == serviceTypeId && s.IsDeleted == false && 
                 (categoryId == null || s.ServiceCategoryId == categoryId), 
            cancellationToken: cancellationToken);

        var serviceDtos = services.Adapt<List<ServiceDto>>();

        return new SuccessListResult<List<ServiceDto>>(serviceDtos);
    }

    public async Task<IResult> DeleteService(int serviceId, CancellationToken cancellationToken)
    {
        var service = await serviceRepository.GetAsync(
            s => s.Id == serviceId && s.IsDeleted == false,
            cancellationToken);

        if (service == null)
        {
            return new ErrorResult(Messages.NotFound);
        }

        service.IsDeleted = true;

        await serviceRepository.UpdateAsync(service, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}