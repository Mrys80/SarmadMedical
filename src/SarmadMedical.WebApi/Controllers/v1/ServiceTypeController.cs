using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.ServiceType;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class ServiceTypeController(
        IHttpContextAccessor httpContextAccessor,
        IServiceTypeService serviceTypeService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddServiceType([FromBody] ServiceTypeAddUpdateDto addUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await serviceTypeService.AddServiceType(addUpdateDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]/{id:int}")]
        public async Task<IActionResult> UpdateServiceType(int id, [FromBody] ServiceTypeAddUpdateDto addUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await serviceTypeService.UpdateServiceType(id, addUpdateDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllServiceType(CancellationToken cancellationToken)
        {
            var result = await serviceTypeService.GetAllServiceType(cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{serviceTypeId:int}")]
        public async Task<IActionResult> DeleteServiceType(int serviceTypeId, CancellationToken cancellationToken)
        {
            var result = await serviceTypeService.DeleteServiceType(serviceTypeId, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}