using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.UserMedicalRecord;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class UserMedicalRecordController(IHttpContextAccessor httpContextAccessor, IUserMedicalRecordService userMedicalRecordService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> AddUserMedicalRecord([FromBody] UserMedicalRecordAddDto userMedicalRecordAddDto, CancellationToken cancellationToken)
    {
        var result = await userMedicalRecordService.AddUserMedicalRecord(userMedicalRecordAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateUserMedicalRecord([FromBody] UserMedicalRecordUpdateDto userMedicalRecordUpdateDto, CancellationToken cancellationToken)
    {
        var result = await userMedicalRecordService.UpdateUserMedicalRecord(userMedicalRecordUpdateDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetUserMedicalRecords(CancellationToken cancellationToken)
    {
        var result = await userMedicalRecordService.GetUserMedicalRecords(CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]/{id:int}")]
    public async Task<IActionResult> GetUserMedicalRecordByUserId(int id, CancellationToken cancellationToken)
    {
        var result = await userMedicalRecordService.GetUserMedicalRecordByUserId(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("[action]/{id:int}")]
    public async Task<IActionResult> DeleteUserMedicalRecord(int id, CancellationToken cancellationToken)
    {
        var result = await userMedicalRecordService.DeleteUserMedicalRecord(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}
