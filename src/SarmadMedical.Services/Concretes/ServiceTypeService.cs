using System.Reflection.Metadata;
using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.ServiceType;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class ServiceTypeService(IRepository<ServiceType> serviceTypeRepository) : IServiceTypeService, IScopedDependency
{
    public async Task<DataResult<ServiceTypeDto>> AddServiceType(ServiceTypeAddUpdateDto addUpdateDto,
        CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var serviceType = new ServiceType
        {
            HasSub = addUpdateDto.HasSub,
            Title = addUpdateDto.Title,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };

        await serviceTypeRepository.AddAsync(serviceType, cancellationToken);

        var serviceTypeDto = serviceType.Adapt<ServiceTypeDto>();

        return new SuccessDataResult<ServiceTypeDto>(serviceTypeDto);
    }

    public async Task<DataResult<ServiceTypeDto>> UpdateServiceType(int id, ServiceTypeAddUpdateDto addUpdateDto,
        CancellationToken cancellationToken)
    {
        var serviceType = await serviceTypeRepository.GetAsync(
            st => st.Id == id && st.IsDeleted == false,
            cancellationToken);

        if (serviceType == null)
        {
            return new ErrorDataResult<ServiceTypeDto>(Messages.NotFound);
        }

        serviceType.Title = addUpdateDto.Title;
        serviceType.HasSub = addUpdateDto.HasSub;

        await serviceTypeRepository.UpdateAsync(serviceType, cancellationToken);

        var serviceTypeDto = serviceType.Adapt<ServiceTypeDto>();

        return new SuccessDataResult<ServiceTypeDto>(serviceTypeDto);
    }

    public async Task<ListResult<List<ServiceTypeDto>>> GetAllServiceType(CancellationToken cancellationToken)
    {
        var serviceTypes = await serviceTypeRepository.GetListAsync(
            st => st.IsDeleted == false, cancellationToken: cancellationToken);

        var serviceTypeDtos = serviceTypes.Adapt<List<ServiceTypeDto>>();

        return new SuccessListResult<List<ServiceTypeDto>>(serviceTypeDtos);
    }

    public async Task<IResult> DeleteServiceType(int serviceTypeId, CancellationToken cancellationToken)
    {
        var serviceType = await serviceTypeRepository.GetAsync(
            st => st.Id == serviceTypeId && st.IsDeleted == false,
            cancellationToken);

        if (serviceType == null)
        {
            return new ErrorResult(Messages.NoAccess);
        }

        serviceType.IsDeleted = true;

        await serviceTypeRepository.UpdateAsync(serviceType, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}