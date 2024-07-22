using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HomeCareCategory;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HomeCareCategoryService (IRepository<HomeCareCategory> homeCareCategoryRepository) : IHomeCareCategoryService,IScopedDependency
{
    private readonly IRepository<HomeCareCategory> _homeCareCategoryRepository = homeCareCategoryRepository;

    public async Task<DataResult<HomeCareCategoryDto>> AddHomeCareCategory(HomeCareCategoryAddDto homeCareCategoryAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var homeCareCategory = new HomeCareCategory
        {
            Title = homeCareCategoryAddDto.Title,
            RegUserId = currentUser.UserId,
            RegDate = DateTime.Now,
            IsDeleted = false
        };

        await homeCareCategoryRepository.AddAsync(homeCareCategory , cancellationToken);

        var homeCareCategoryDto = homeCareCategory.Adapt<HomeCareCategoryDto>();

        return new SuccessDataResult<HomeCareCategoryDto>(homeCareCategoryDto);
    }

    public async Task<DataResult<HomeCareCategoryDto>> UpdateHomeCareCategory(HomeCareCategoryUpdateDto homeCareCategoryUpdateDto, CancellationToken cancellationToken)
    {
        var homeCareCategory = await homeCareCategoryRepository.GetAsync(
            hcc =>
                hcc.Id == homeCareCategoryUpdateDto.Id &&
                hcc.IsDeleted == false,
            cancellationToken);

        homeCareCategory.Title = homeCareCategoryUpdateDto.Title;

        await homeCareCategoryRepository.UpdateAsync(homeCareCategory, cancellationToken);

        var homeCareCategoryDto = homeCareCategory.Adapt<HomeCareCategoryDto>();

        return new SuccessDataResult<HomeCareCategoryDto>(homeCareCategoryDto);
    }

    public async Task<ListResult<List<HomeCareCategoryDto>>> GetAllHomeCareCategories(CancellationToken cancellationToken)
    {
        var homeCareCategories = await homeCareCategoryRepository.GetListAsync(
            hcc =>
                hcc.IsDeleted == false,
            cancellationToken: cancellationToken);

        var homeCareCategoriesDtos = homeCareCategories.Adapt<List<HomeCareCategoryDto>>();

        return new SuccessListResult<List<HomeCareCategoryDto>>(homeCareCategoriesDtos);
    }

    public async Task<Result> DeleteHomeCareCategory(int id, CancellationToken cancellationToken)
    {
        var homeCareCategory = await homeCareCategoryRepository.GetAsync(
            hcc =>
                hcc.IsDeleted == false,
            cancellationToken);

        homeCareCategory.IsDeleted = true;

        await homeCareCategoryRepository.UpdateAsync(homeCareCategory, cancellationToken);
        
        return new SuccessResult(Messages.SuccessfullyDone);
    }
}