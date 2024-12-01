using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.HealthMgazine;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class HealthMagazineController(
        IHttpContextAccessor httpContextAccessor,
        IHealthMagazineService healthMagazineService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddHealthMagazine([FromBody] HealthMagazineAddDto healthMagazineAddDto,
            CancellationToken cancellationToken)
        {
            var result =
                await healthMagazineService.AddHealthMagazine(healthMagazineAddDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateHealthMagazine(
            [FromBody] HealthMagazineUpdateDto healthMagazineUpdateDto, CancellationToken cancellationToken)
        {
            var result =
                await healthMagazineService.UpdateHealthMagazine(healthMagazineUpdateDto, CurrentUser,
                    cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllHealthMagazines(HealthMagazineGetDto healthMagazineGetDto,
            CancellationToken cancellationToken)
        {
            var result = await healthMagazineService.GetAllHealthMagazines(healthMagazineGetDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> GetHealthMagazineById(int id, CancellationToken cancellationToken)
        {
            var result = await healthMagazineService.GetHealthMagazineById(id, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> DeleteHealthMagazine(int id, CancellationToken cancellationToken)
        {
            var result = await healthMagazineService.DeleteHealthMagazine(id, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetNewestHealthMag(CancellationToken cancellationToken)
        {
            var result = await healthMagazineService.GetNewestHealthMag(cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}