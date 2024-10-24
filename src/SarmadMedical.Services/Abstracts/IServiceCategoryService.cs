using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.ServiceCategory;

namespace SarmadMedical.Services.Abstracts;

public interface IServiceCategoryService
{
    Task<DataResult<ServiceCategoryDto>> AddServiceCategory(
        ServiceCategoryAddUpdateDto addUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<ServiceCategoryDto>> UpdateServiceCategory(int id,ServiceCategoryAddUpdateDto addUpdateDto,
        CancellationToken cancellationToken);

    Task<ListResult<List<ServiceCategoryDto>>> GetAllServiceCategories(int serviceTypeId,
        CancellationToken cancellationToken);
    
    Task<IResult> DeleteServiceCategory(int serviceCategoryId,
        CancellationToken cancellationToken);
}