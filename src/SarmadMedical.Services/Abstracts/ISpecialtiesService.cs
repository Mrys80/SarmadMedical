using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Specialties;

namespace SarmadMedical.Services.Abstracts;

public interface ISpecialtiesService
{
    Task<DataResult<SpecialtiesDto>> AddSpecialties(SpecialtiesAddDto specialtiesAddDto, CurrentUserDto currentUser, CancellationToken cancellationToken);
        
    Task<DataResult<SpecialtiesDto>> UpdateSpecialties(SpecialtiesUpdateDto specialtiesUpdateDto, CurrentUserDto currentUser, CancellationToken cancellationToken);
        
    Task<ListResult<List<SpecialtiesDto>>> GetAllSpecialties(SpecialtiesGetDto specialtiesGetDto, CancellationToken cancellationToken);
    
    Task<Result> DeleteSpecialties(int id, CurrentUserDto currentUser, CancellationToken cancellationToken);
}