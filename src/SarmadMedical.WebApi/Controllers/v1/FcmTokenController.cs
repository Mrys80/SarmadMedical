using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]

public class FcmTokenController: BaseController
{
    private readonly IFcmTokenService _fcmTokenService;

    public FcmTokenController(IHttpContextAccessor httpContextAccessor, IFcmTokenService fcmTokenService ) : base(
        httpContextAccessor)
    {
        _fcmTokenService = fcmTokenService ;
    }
    
    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateFcmToken([FromBody] string token,CurrentUserDto currentUser,CancellationToken cancellationToken)
    {
        var result = await _fcmTokenService.UpdateFcmToken(token , currentUser , cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}