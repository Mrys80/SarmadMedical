using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.DrugAllergy;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class DrugAllergyController(IHttpContextAccessor httpContextAccessor, IDrugAllergyService drugAllergyService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> AddDrugAllergy([FromBody] DrugAllergyAddDto drugAllergyAddDto,
        CancellationToken cancellationToken)
    {
        var result = await drugAllergyService.AddDrugAllergy(drugAllergyAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateDrugAllergy([FromBody] DrugAllergyUpdateDto drugAllergyUpdateDto,
        CancellationToken cancellationToken)
    {
        var result = await drugAllergyService.UpdateDrugAllergy(drugAllergyUpdateDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllDrugAllergies(CancellationToken cancellationToken)
    {
        var result = await drugAllergyService.GetAllDrugAllergies(cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("[action]/{id:int}")]
    public async Task<IActionResult> DeleteDrugAllergy(int id, CancellationToken cancellationToken)
    {
        var result = await drugAllergyService.DeleteDrugAllergy(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}