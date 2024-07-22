using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthBankCategory;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HealthBankCategoryService(IRepository<HealthBankCategory> healthBankCategoryRepository)
    : IHealthBankCategoryService, IScopedDependency
{
    private readonly IRepository<HealthBankCategory> _healthBankCategoryRepository = healthBankCategoryRepository;


    public async Task<DataResult<HealthBankCategoryDto>> AddHealthBankCategory(HealthBankCategoryAddDto healthBankCategoryAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthBankCategory = new HealthBankCategory
        {
            ImageId = healthBankCategoryAddDto.ImageId,
            Title = healthBankCategoryAddDto.Title,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };

        await healthBankCategoryRepository.AddAsync(healthBankCategory, cancellationToken);

        var healthBankCategoryDto = healthBankCategory.Adapt<HealthBankCategoryDto>();

        return new SuccessDataResult<HealthBankCategoryDto>(healthBankCategoryDto);
    }

    public async Task<DataResult<HealthBankCategoryDto>> UpdateHealthBankCategory(HealthBankCategoryUpdateDto healthBankCategoryUpdateDto,
        CancellationToken cancellationToken)
    {
        var healthBankCategory = await healthBankCategoryRepository.GetAsync(
            hbm =>
                hbm.Id == healthBankCategoryUpdateDto.Id &&
                hbm.IsDeleted == false,
            cancellationToken
        );

        healthBankCategory.Title = healthBankCategoryUpdateDto.Title;
        healthBankCategory.ImageId = healthBankCategoryUpdateDto.ImageId;

        await healthBankCategoryRepository.UpdateAsync(healthBankCategory, cancellationToken);

        var hbcDto = healthBankCategory.Adapt<HealthBankCategoryDto>();

        return new SuccessDataResult<HealthBankCategoryDto>(hbcDto);
    }

    public async Task<ListResult<List<HealthBankCategoryDto>>> GetAllHealthBankCategories(CancellationToken cancellationToken)
    {
        var healthBankCategories = await healthBankCategoryRepository.GetListAsync(
            hbc =>
                hbc.IsDeleted == false,
            cancellationToken: cancellationToken);
        
        var hbcDtos = healthBankCategories.Adapt<List<HealthBankCategoryDto>>();

        return new SuccessListResult<List<HealthBankCategoryDto>>(hbcDtos); 
    }

    public async Task<Result> DeleteHealthBankCategory(int id, CancellationToken cancellationToken)
    {
        var healthBankCategory = await healthBankCategoryRepository.GetAsync(
            hbc =>
                hbc.Id == id &&
                hbc.IsDeleted == false,
            cancellationToken
        );

        healthBankCategory.IsDeleted = true;

        await healthBankCategoryRepository.UpdateAsync(healthBankCategory, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}