using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthBank;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;

namespace SarmadMedical.Services.Abstracts;

public interface IHealthBankService
{
    Task<DataResult<HealthBankDto>> AddHealthBank(HealthBankAddDto healthBankAddDto ,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<HealthBankDto>> UpdateHealthBank(HealthBankUpdateDto healthBankUpdateDto, CurrentUserDto currentUser ,CancellationToken cancellationToken);
        
    Task<ListResult<List<HealthBankDto>>> GetAllHealthBanks(HealthBankGetDto healthBankGetDto,CancellationToken cancellationToken);
    
    Task<DataResult<HealthBankCompleteDto>> GetHealthBankById(int id, CancellationToken cancellationToken);

    Task<ListResult<List<HealthBankCategorySummaryDto>>> GetHealthBankCategorySummaries(
        CancellationToken cancellationToken);
    
    Task<Result> DeleteHealthBank(int id,CurrentUserDto currentUser,CancellationToken cancellationToken);
}