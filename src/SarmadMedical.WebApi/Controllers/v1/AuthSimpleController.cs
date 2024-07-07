using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Auth;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class AuthSimpleController : BaseSimpleController
{
    private readonly IAuthService _authSimpleService;

    public AuthSimpleController(IAuthService authSimpleService)
    {
        _authSimpleService = authSimpleService;
    }

    
    [HttpPost("[action]")]
    [AllowAnonymous]
    public async Task<IActionResult> OtpLogin([FromBody] OtpDto otpDto, CancellationToken cancellationToken)
    {
        var result = await _authSimpleService.OtpLogin(otpDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> UserSignUp([FromQuery] string phoneNumber, CancellationToken cancellationToken)
    {
        var result = await _authSimpleService.UserSignUp(phoneNumber, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}