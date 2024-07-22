using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HomeCareCategory;

namespace SarmadMedical.Services.Abstracts;

public interface IHomeCareCategoryService
{
    Task<DataResult<HomeCareCategoryDto>> AddHomeCareCategory(HomeCareCategoryAddDto homeCareCategoryAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<HomeCareCategoryDto>> UpdateHomeCareCategory(HomeCareCategoryUpdateDto homeCareCategoryUpdateDto, CancellationToken cancellationToken);
    
    Task<ListResult<List<HomeCareCategoryDto>>> GetAllHomeCareCategories(CancellationToken cancellationToken);
    
    Task<Result> DeleteHomeCareCategory(int id, CancellationToken cancellationToken);
}