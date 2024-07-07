using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Auth;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class AuthController : BaseSimpleController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    

    

    
}