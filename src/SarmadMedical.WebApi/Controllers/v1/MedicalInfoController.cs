using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.MedicalInfo;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]

public class MedicalInfoController(
    IHttpContextAccessor httpContextAccessor,
    IMedicalInfoService medicalInfoService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> SetMedicalInfo([FromBody] MedicalInfoAddDto medicalInfoAddDto,
        CancellationToken cancellationToken)
    {
        var result = await medicalInfoService.SetMedicalInfo(medicalInfoAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetMedicalInfoById(CancellationToken cancellationToken)
    {
        var result = await medicalInfoService.GetMedicalInfoById(CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetMedicalInfoByUserId([FromQuery]int userId,CancellationToken cancellationToken)
    {
        var result = await medicalInfoService.GetMedicalInfoByUserId(userId, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}