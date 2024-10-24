using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Service;
using SarmadMedical.Entities.Dto.ServiceCategory;

namespace SarmadMedical.Services.Abstracts;

public interface IServiceService
{
    Task<DataResult<ServiceDto>> AddService(
        ServiceAddUpdateDto addUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<ServiceDto>> UpdateService(int id,ServiceAddUpdateDto addUpdateDto,
        CancellationToken cancellationToken);

    Task<ListResult<List<ServiceDto>>> GetAllService(int? categoryId,int serviceId,
        CancellationToken cancellationToken);

    Task<IResult> DeleteService(int serviceId,
        CancellationToken cancellationToken);
}