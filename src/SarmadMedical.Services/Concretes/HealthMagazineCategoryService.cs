using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HealthMagazineCategoryService
    : IHealthMagazineCategoryService, IScopedDependency
{
    private readonly IRepository<HealthMagazineCategory> _healthMagazineCategoryRepository;

    public HealthMagazineCategoryService(IRepository<HealthMagazineCategory> healthMagazineCategoryRepository)
    {
        _healthMagazineCategoryRepository = healthMagazineCategoryRepository;
    }


    public async Task<DataResult<HealthMagazineCategoryDto>> AddHealthMagazineCategory(
        HealthMagazineCategoryAddDto healthMagazineCategoryAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthMagazineCategory = new HealthMagazineCategory
        {
            Title = healthMagazineCategoryAddDto.Title,
            ImageId = healthMagazineCategoryAddDto.ImageId,
            RegUserId = currentUser.UserId,
            RegDate = DateTime.Now,
            IsDeleted = false
        };

        await _healthMagazineCategoryRepository.AddAsync(healthMagazineCategory, cancellationToken);

        var healthMagazineCategoryDto = healthMagazineCategory.Adapt<HealthMagazineCategoryDto>();

        return new SuccessDataResult<HealthMagazineCategoryDto>(healthMagazineCategoryDto);
    }

    public async Task<DataResult<HealthMagazineCategoryDto>> UpdateHealthMagazineCategory(
        HealthMagazineCategoryUpdateDto healthMagazineCategoryUpdateDto,
        CancellationToken cancellationToken)
    {
        var healthMgazineCategory = await _healthMagazineCategoryRepository.GetAsync(
            hc =>
                hc.Id == healthMagazineCategoryUpdateDto.Id &&
                hc.IsDeleted == false,
            cancellationToken
        );

        healthMgazineCategory.Title = healthMagazineCategoryUpdateDto.Title;
        healthMgazineCategory.ImageId = healthMagazineCategoryUpdateDto.ImageId;

        await _healthMagazineCategoryRepository.UpdateAsync(healthMgazineCategory, cancellationToken);

        var hcDto = healthMgazineCategory.Adapt<HealthMagazineCategoryDto>();

        return new SuccessDataResult<HealthMagazineCategoryDto>(hcDto);
    }

    public async Task<ListResult<List<HealthMagazineCategoryDto>>> GetAllHealthMagazineCategories(
        HealthMagazineCategoryGetDto healthMagazineCategoryGetDto,
        CancellationToken cancellationToken)
    {
        var healthMagazineCategories = await _healthMagazineCategoryRepository.GetListAsync
        (hmc =>
                hmc.IsDeleted == false,
            healthMagazineCategoryGetDto.Offset,
            healthMagazineCategoryGetDto.Limit,
            cancellationToken
        );


        var hmcDtos = healthMagazineCategories.Adapt<List<HealthMagazineCategoryDto>>();

        return new SuccessListResult<List<HealthMagazineCategoryDto>>(hmcDtos);
    }

    public async Task<Result> DeleteHealthMagazineCategory(int id, CancellationToken cancellationToken)
    {
        var healthMgazineCategory = await _healthMagazineCategoryRepository.GetAsync(
            hc =>
                hc.Id == id &&
                hc.IsDeleted == false,
            cancellationToken
        );

        healthMgazineCategory.IsDeleted = true;

        await _healthMagazineCategoryRepository.UpdateAsync(healthMgazineCategory, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);

        //Todo:"Let's not forget that the magazines category also needs to be deleted."
    }
}