using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Common.Utilities.Constants;
using SarmadMedical.Common.Utilities.Extensions;
using SarmadMedical.Entities.Dto;
using SarmadMedical.WebFramework.Attributes;

namespace SarmadMedical.WebFramework.Api;

[Authorize]
[ServiceFilter(typeof(SessionValidatorAttribute))]
public class BaseController : BaseSimpleController
{
    protected readonly CurrentUserDto CurrentUser;

    public BaseController(IHttpContextAccessor httpContextAccessor)
    {
        var claims = httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
        var userId = claims.FindFirst(ClaimTypes.NameIdentifier).Value.ToInt();
        var username = claims.FindFirst(ClaimTypes.Name).Value;
        var role = claims.FindFirst(ClaimTypes.Role).Value;
        var sessionId = claims.FindFirst(Constants.SessionId).Value;
        CurrentUser = new CurrentUserDto { UserId = userId, Username = username, Role = role, SessionId = sessionId};
    }
}