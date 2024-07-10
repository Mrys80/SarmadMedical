using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class HealthMagazineCategoryController : BaseController
{
    private readonly IHealthMagazineCategoryService _healthMagazineCategoryService;

    public HealthMagazineCategoryController(IHttpContextAccessor httpContextAccessor, IHealthMagazineCategoryService healthMagazineCategoryService) : base(httpContextAccessor)
    {
        _healthMagazineCategoryService = healthMagazineCategoryService;
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> AddHealthMagazineCategory([FromBody] HealthMagazineCategoryAddDto healthMagazineCategoryAddDto, CancellationToken cancellationToken)
    {
        var result = await _healthMagazineCategoryService.AddHealthMagazineCategory(healthMagazineCategoryAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateHealthMagazineCategory([FromBody] HealthMagazineCategoryUpdateDto healthMagazineCategoryUpdateDto, CancellationToken cancellationToken)
    {
        var result = await _healthMagazineCategoryService.UpdateHealthMagazineCategory(healthMagazineCategoryUpdateDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllHealthMagazineCategories([FromBody] HealthMagazineCategoryGetDto healthMagazineCategoryGetDto, CancellationToken cancellationToken)
    {
        var result = await _healthMagazineCategoryService.GetAllHealthMagazineCategories(healthMagazineCategoryGetDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("[action]/{id}")]
    public async Task<IActionResult> DeleteHealthMagazineCategory(int id, CancellationToken cancellationToken)
    {
        var result = await _healthMagazineCategoryService.DeleteHealthMagazineCategory(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
