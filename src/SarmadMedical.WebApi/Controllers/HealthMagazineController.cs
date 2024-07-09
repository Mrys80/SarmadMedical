using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers;

[ApiVersion("1")]


public class HealthMagazineController : BaseController
{
    private readonly IHealthMagazineService _healthMagazineService;

    
    public HealthMagazineController(IHttpContextAccessor httpContextAccessor, IHealthMagazineService healthMagazineService) : base(httpContextAccessor)
    {
        _healthMagazineService = healthMagazineService;
    }
    
    
}