using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Disease;

namespace SarmadMedical.Services.Abstracts;

public interface IDiseaseService
{
    Task<DataResult<DiseaseDto>> AddDisease(DiseaseAddDto diseaseAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<DiseaseDto>> UpdateDisease(DiseaseUpdateDto diseaseUpdateDto, CancellationToken cancellationToken);
    
    Task<ListResult<List<DiseaseDto>>> GetAllDiseases(CancellationToken cancellationToken);
    
    Task<Result> DeleteDisease(int id, CancellationToken cancellationToken);
}