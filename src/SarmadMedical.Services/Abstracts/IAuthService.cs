using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Auth;

namespace SarmadMedical.Services.Abstracts;

public interface IAuthService
{
    Task<IDataResult<LoginResultDto>> Login(LoginDto loginDto, CancellationToken cancellationToken);

    Task<IResult> Logout(CurrentUserDto currentUser, CancellationToken cancellationToken);
}