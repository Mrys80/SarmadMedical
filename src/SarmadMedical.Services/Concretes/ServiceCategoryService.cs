using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.ServiceCategory;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class ServiceCategoryService(IRepository<ServiceCategory> serviceCategoryRepository)
    : IServiceCategoryService, IScopedDependency
{
    public async Task<DataResult<ServiceCategoryDto>> AddServiceCategory(ServiceCategoryAddUpdateDto addUpdateDto,
        CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var serviceCategory = new ServiceCategory
        {
            Title = addUpdateDto.Title,
            Description = addUpdateDto.Description,
            Image = addUpdateDto.Image,
            ServiceTypeId = addUpdateDto.ServiceTypeId,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };

        await serviceCategoryRepository.AddAsync(serviceCategory, cancellationToken);

        var serviceCategoryDto = serviceCategory.Adapt<ServiceCategoryDto>();

        return new SuccessDataResult<ServiceCategoryDto>(serviceCategoryDto);
    }

    public async Task<DataResult<ServiceCategoryDto>> UpdateServiceCategory(int id,
        ServiceCategoryAddUpdateDto addUpdateDto, CancellationToken cancellationToken)
    {
        var serviceCategory = await serviceCategoryRepository.GetAsync(
            sc => sc.Id == id && sc.IsDeleted == false,
            cancellationToken);

        if (serviceCategory == null)
        {
            return new ErrorDataResult<ServiceCategoryDto>(Messages.NotFound);
        }

        serviceCategory.Title = addUpdateDto.Title;
        serviceCategory.Description = addUpdateDto.Description;
        serviceCategory.Image = addUpdateDto.Image;
        serviceCategory.ServiceTypeId = addUpdateDto.ServiceTypeId;

        await serviceCategoryRepository.UpdateAsync(serviceCategory, cancellationToken);

        var serviceCategoryDto = serviceCategory.Adapt<ServiceCategoryDto>();

        return new SuccessDataResult<ServiceCategoryDto>(serviceCategoryDto);
    }

    public async Task<ListResult<List<ServiceCategoryDto>>> GetAllServiceCategories(int serviceTypeId,
        CancellationToken cancellationToken)
    {
        var serviceCategories = await serviceCategoryRepository.GetListAsync(
            sc => sc.ServiceTypeId == serviceTypeId && sc.IsDeleted == false, cancellationToken: cancellationToken);

        var serviceCategoryDtos = serviceCategories.Adapt<List<ServiceCategoryDto>>();

        return new SuccessListResult<List<ServiceCategoryDto>>(serviceCategoryDtos);
    }

    public async Task<IResult> DeleteServiceCategory(int serviceCategoryId, CancellationToken cancellationToken)
    {
        var serviceCategory = await serviceCategoryRepository.GetAsync(
            sc => sc.Id == serviceCategoryId && sc.IsDeleted == false,
            cancellationToken);

        if (serviceCategory == null)
        {
            return new ErrorResult(Messages.NotFound);
        }

        serviceCategory.IsDeleted = true;

        await serviceCategoryRepository.UpdateAsync(serviceCategory, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}