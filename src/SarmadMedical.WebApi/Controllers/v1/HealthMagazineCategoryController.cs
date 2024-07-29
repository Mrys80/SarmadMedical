using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.HealthMagazineCategory;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class HealthMagazineCategoryController(
    IHttpContextAccessor httpContextAccessor,
    IHealthMagazineCategoryService healthMagazineCategoryService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> AddHealthMagazineCategory([FromBody] HealthMagazineCategoryAddDto healthMagazineCategoryAddDto, CancellationToken cancellationToken)
    {
        var result = await healthMagazineCategoryService.AddHealthMagazineCategory(healthMagazineCategoryAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateHealthMagazineCategory([FromBody] HealthMagazineCategoryUpdateDto healthMagazineCategoryUpdateDto, CancellationToken cancellationToken)
    {
        var result = await healthMagazineCategoryService.UpdateHealthMagazineCategory(healthMagazineCategoryUpdateDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllHealthMagazineCategories([FromBody] HealthMagazineCategoryGetDto healthMagazineCategoryGetDto, CancellationToken cancellationToken)
    {
        var result = await healthMagazineCategoryService.GetAllHealthMagazineCategories(healthMagazineCategoryGetDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("[action]/{id:int}")]
    public async Task<IActionResult> DeleteHealthMagazineCategory(int id, CancellationToken cancellationToken)
    {
        var result = await healthMagazineCategoryService.DeleteHealthMagazineCategory(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
