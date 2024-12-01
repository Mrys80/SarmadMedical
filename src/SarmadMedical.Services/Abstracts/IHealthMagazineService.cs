using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMgazine;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;

namespace SarmadMedical.Services.Abstracts
{
    public interface IHealthMagazineService
    {
        Task<DataResult<HealthMagazineDto>> AddHealthMagazine(HealthMagazineAddDto healthMagazineAddDto, CurrentUserDto currentUser, CancellationToken cancellationToken);
        
        Task<DataResult<HealthMagazineDto>> UpdateHealthMagazine(HealthMagazineUpdateDto healthMagazineUpdateDto, CurrentUserDto currentUser, CancellationToken cancellationToken);
        
        Task<ListResult<List<HealthMagazinesDto>>> GetAllHealthMagazines(HealthMagazineGetDto healthMagazineGetDto, CancellationToken cancellationToken);
        
        Task<DataResult<HealthMagazineDto>> GetHealthMagazineById(int id, CancellationToken cancellationToken);
        
        Task<Result> DeleteHealthMagazine(int id, CurrentUserDto currentUser, CancellationToken cancellationToken);
        
        Task<ListResult<List<HealthMagazineDto>>> GetNewestHealthMag(CancellationToken cancellationToken);

    }
}