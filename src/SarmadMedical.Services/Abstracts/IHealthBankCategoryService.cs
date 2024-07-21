using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthBankCategory;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;

namespace SarmadMedical.Services.Abstracts;

public interface IHealthBankCategoryService
{
    Task<DataResult<HealthBankCategoryDto>> AddHealthBankCategory(HealthBankCategoryAddDto healthBankCategoryAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<HealthBankCategoryDto>> UpdateHealthBankCategory(HealthBankCategoryUpdateDto healthBankCategoryUpdateDto, CancellationToken cancellationToken);
    
    Task<ListResult<List<HealthBankCategoryDto>>> GetAllHealthBankCategories(CancellationToken cancellationToken);
    
    Task<Result> DeleteHealthBankCategory(int id, CancellationToken cancellationToken);

}