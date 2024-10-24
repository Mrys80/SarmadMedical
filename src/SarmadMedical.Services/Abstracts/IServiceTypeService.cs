using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMgazine;
using SarmadMedical.Entities.Dto.ServiceType;

namespace SarmadMedical.Services.Abstracts;

public interface IServiceTypeService
{
    Task<DataResult<ServiceTypeDto>> AddServiceType(ServiceTypeAddUpdateDto addUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<ServiceTypeDto>> UpdateServiceType(int id,ServiceTypeAddUpdateDto addUpdateDto,
        CancellationToken cancellationToken);

    Task<ListResult<List<ServiceTypeDto>>> GetAllServiceType(
        CancellationToken cancellationToken);

    Task<IResult> DeleteServiceType(int serviceTypeId,
        CancellationToken cancellationToken);
}