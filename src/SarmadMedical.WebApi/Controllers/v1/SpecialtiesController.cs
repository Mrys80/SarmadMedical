using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Specialties;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class SpecialtiesController(
        IHttpContextAccessor httpContextAccessor,
        ISpecialtiesService specialtiesService)
        : BaseController(httpContextAccessor)
    {
        
        [HttpPost("[action]")]
        public async Task<IActionResult> AddSpecialties([FromBody] SpecialtiesAddDto specialtiesAddDto, CancellationToken cancellationToken)
        {
            var result = await specialtiesService.AddSpecialties(specialtiesAddDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateSpecialties([FromBody] SpecialtiesUpdateDto specialtiesUpdateDto, CancellationToken cancellationToken)
        {
            var result = await specialtiesService.UpdateSpecialties(specialtiesUpdateDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllSpecialties(SpecialtiesGetDto specialtiesGetDto, CancellationToken cancellationToken)
        {
            var result = await specialtiesService.GetAllSpecialties(specialtiesGetDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> DeleteSpecialties(int id, CancellationToken cancellationToken)
        {
            var result = await specialtiesService.DeleteSpecialties(id, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}