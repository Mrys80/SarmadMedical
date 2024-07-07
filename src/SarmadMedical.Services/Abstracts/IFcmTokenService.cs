using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;

namespace SarmadMedical.Services.Abstracts;

public interface IFcmTokenService
{
    Task<IResult> UpdateFcmToken(string token, CurrentUserDto currentUser ,CancellationToken cancellationToken);

}