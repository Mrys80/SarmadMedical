using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.FoodAllergy;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1;

[ApiVersion("1")]
public class FoodAllergyController(IHttpContextAccessor httpContextAccessor, IFoodAllergyService foodAllergyService)
    : BaseController(httpContextAccessor)
{
    [HttpPost("[action]")]
    public async Task<IActionResult> AddFoodAllergy([FromBody] FoodAllergyAddDto foodAllergyAddDto,
        CancellationToken cancellationToken)
    {
        var result = await foodAllergyService.AddFoodAllergy(foodAllergyAddDto, CurrentUser, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("[action]")]
    public async Task<IActionResult> UpdateFoodAllergy([FromBody] FoodAllergyUpdateDto foodAllergyUpdateDto,
        CancellationToken cancellationToken)
    {
        var result = await foodAllergyService.UpdateFoodAllergy(foodAllergyUpdateDto, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAllFoodAllergies(CancellationToken cancellationToken)
    {
        var result = await foodAllergyService.GetAllFoodAllergies(cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("[action]/{id:int}")]
    public async Task<IActionResult> DeleteFoodAllergy(int id, CancellationToken cancellationToken)
    {
        var result = await foodAllergyService.DeleteFoodAllergy(id, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
}