using Mapster;
using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HealthMagazineCategoryService(IRepository<HealthMagazineCategory> healthMagazineCategoryRepository)
    : IHealthMagazineCategoryService, IScopedDependency
{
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

        await healthMagazineCategoryRepository.AddAsync(healthMagazineCategory, cancellationToken);

        var healthMagazineCategoryDto = healthMagazineCategory.Adapt<HealthMagazineCategoryDto>();

        return new SuccessDataResult<HealthMagazineCategoryDto>(healthMagazineCategoryDto);
    }

    public async Task<DataResult<HealthMagazineCategoryDto>> UpdateHealthMagazineCategory(
        HealthMagazineCategoryUpdateDto healthMagazineCategoryUpdateDto,
        CancellationToken cancellationToken)
    {
        var healthMgazineCategory = await healthMagazineCategoryRepository.GetAsync(
            hc =>
                hc.Id == healthMagazineCategoryUpdateDto.Id &&
                hc.IsDeleted == false,
            cancellationToken
        );

        healthMgazineCategory.Title = healthMagazineCategoryUpdateDto.Title;
        healthMgazineCategory.ImageId = healthMagazineCategoryUpdateDto.ImageId;

        await healthMagazineCategoryRepository.UpdateAsync(healthMgazineCategory, cancellationToken);

        var hcDto = healthMgazineCategory.Adapt<HealthMagazineCategoryDto>();

        return new SuccessDataResult<HealthMagazineCategoryDto>(hcDto);
    }

    public async Task<ListResult<List<HealthMagazineCategoryDto>>> GetAllHealthMagazineCategories(
        HealthMagazineCategoryGetDto healthMagazineCategoryGetDto,
        CancellationToken cancellationToken)
    {
        var query = healthMagazineCategoryRepository.TableNoTracking
            .Where(hb => hb.IsDeleted == false);

        if (!string.IsNullOrEmpty(healthMagazineCategoryGetDto.Search))
        {
            query = query.Where(hb =>
                hb.Title.Contains(healthMagazineCategoryGetDto.Search));
        }

        query = query.Skip(healthMagazineCategoryGetDto.Offset).Take(healthMagazineCategoryGetDto.Limit);


        var healthMagazineCategories = await query.ToListAsync(cancellationToken);

        var hmcDtos = healthMagazineCategories.Adapt<List<HealthMagazineCategoryDto>>();

        return new SuccessListResult<List<HealthMagazineCategoryDto>>(hmcDtos);
    }

    public async Task<Result> DeleteHealthMagazineCategory(int id, CancellationToken cancellationToken)
    {
        var healthMgazineCategory = await healthMagazineCategoryRepository.GetAsync(
            hc =>
                hc.Id == id &&
                hc.IsDeleted == false,
            cancellationToken
        );

        healthMgazineCategory.IsDeleted = true;

        await healthMagazineCategoryRepository.UpdateAsync(healthMgazineCategory, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);

        //Todo:"Let's not forget that the magazines category also needs to be deleted."
    }
}