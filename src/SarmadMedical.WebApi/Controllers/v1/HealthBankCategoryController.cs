using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.HealthBankCategory;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class HealthBankCategoryController(
    IHttpContextAccessor httpContextAccessor,
    IHealthBankCategoryService healthBankCategoryService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> AddHealthBankCategory([FromBody] HealthBankCategoryAddDto healthBankCategoryAddDto, CancellationToken cancellationToken)
    {
        var result = await healthBankCategoryService.AddHealthBankCategory(healthBankCategoryAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }   

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateHealthBankCategory([FromBody] HealthBankCategoryUpdateDto healthBankCategoryUpdateDto, CancellationToken cancellationToken)
    {
        var result = await healthBankCategoryService.UpdateHealthBankCategory(healthBankCategoryUpdateDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllHealthBankCategories(CancellationToken cancellationToken)
    {
        var result = await healthBankCategoryService.GetAllHealthBankCategories(cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("[action]/{id:int}")]
    public async Task<IActionResult> DeleteHealthBankCategory(int id, CancellationToken cancellationToken)
    {
        var result = await healthBankCategoryService.DeleteHealthBankCategory(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
