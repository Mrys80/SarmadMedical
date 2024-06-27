using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto.Session;

namespace SarmadMedical.Services.Abstracts;

public interface ISessionService
{
    Task<IDataResult<SessionDto>> Get(Guid id, CancellationToken cancellationToken);
    Task<IDataResult<SessionDto>> Add(SessionAddDto sessionAddDto, CancellationToken cancellationToken);
}