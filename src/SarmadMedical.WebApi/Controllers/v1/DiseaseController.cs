using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Disease;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class DiseaseController(IHttpContextAccessor httpContextAccessor, IDiseaseService diseaseService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddDisease([FromBody] DiseaseAddDto diseaseAddDto,
            CancellationToken cancellationToken)
        {
            var result = await diseaseService.AddDisease(diseaseAddDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateDisease([FromBody] DiseaseUpdateDto diseaseUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await diseaseService.UpdateDisease(diseaseUpdateDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllDiseases(CancellationToken cancellationToken)
        {
            var result = await diseaseService.GetAllDiseases(cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> DeleteDisease(int id, CancellationToken cancellationToken)
        {
            var result = await diseaseService.DeleteDisease(id, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}