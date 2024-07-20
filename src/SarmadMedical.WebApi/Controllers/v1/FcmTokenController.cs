using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]

public class FcmTokenController(IHttpContextAccessor httpContextAccessor, IFcmTokenService fcmTokenService)
    : BaseController(httpContextAccessor)
{
    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateFcmToken([FromBody] string token,CancellationToken cancellationToken)
    {
        var result = await fcmTokenService.UpdateFcmToken(token , CurrentUser , cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}