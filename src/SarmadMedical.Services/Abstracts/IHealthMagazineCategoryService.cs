using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;
using SarmadMedical.Common.Utilities.Results;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SarmadMedical.Entities.Dto;

namespace SarmadMedical.Services.Abstracts
{
    public interface IHealthMagazineCategoryService
    {
        Task<DataResult<HealthMagazineCategoryDto>> AddHealthMagazineCategory(HealthMagazineCategoryAddDto healthMagazineCategoryAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
        Task<DataResult<HealthMagazineCategoryDto>> UpdateHealthMagazineCategory(HealthMagazineCategoryUpdateDto healthMagazineCategoryUpdateDto, CancellationToken cancellationToken);
        
        Task<ListResult<List<HealthMagazineCategoryDto>>> GetAllHealthMagazineCategories(HealthMagazineCategoryGetDto healthMagazineCategoryGetDto,CancellationToken cancellationToken);
        
        Task<Result> DeleteHealthMagazineCategory(int id, CancellationToken cancellationToken);
    }
}