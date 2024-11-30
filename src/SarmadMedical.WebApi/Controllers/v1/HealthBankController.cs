using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.HealthBank;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class HealthBankController(IHttpContextAccessor httpContextAccessor, IHealthBankService healthBankService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> AddHealthBank([FromBody] HealthBankAddDto healthBankAddDto,
        CancellationToken cancellationToken)
    {
        var result = await healthBankService.AddHealthBank(healthBankAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateHealthBank([FromBody] HealthBankUpdateDto healthBankUpdateDto,
        CancellationToken cancellationToken)
    {
        var result = await healthBankService.UpdateHealthBank(healthBankUpdateDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllHealthBanks(HealthBankGetDto healthBankGetDto,
        CancellationToken cancellationToken)
    {
        var result = await healthBankService.GetAllHealthBanks(healthBankGetDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]/{id:int}")]
    public async Task<IActionResult> GetHealthBankById(int id, CancellationToken cancellationToken)
    {
        var result = await healthBankService.GetHealthBankById(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetHealthBankCategorySummaries(CancellationToken cancellationToken)
    {
        var result = await healthBankService.GetHealthBankCategorySummaries(cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }


    [HttpDelete("[action]/{id:int}")]
    public async Task<IActionResult> DeleteHealthBank(int id, CancellationToken cancellationToken)
    {
        var result = await healthBankService.DeleteHealthBank(id, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}