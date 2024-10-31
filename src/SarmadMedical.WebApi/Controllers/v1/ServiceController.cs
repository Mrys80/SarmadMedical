using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Service;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class ServiceController(
        IHttpContextAccessor httpContextAccessor,
        IServiceService serviceService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddService([FromBody] ServiceAddUpdateDto addUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await serviceService.AddService(addUpdateDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]/{id:int}")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] ServiceAddUpdateDto addUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await serviceService.UpdateService(id, addUpdateDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllService([FromQuery] int? categoryId, [FromQuery] int serviceId,
            CancellationToken cancellationToken)
        {
            var result = await serviceService.GetAllService(categoryId, serviceId, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{serviceId:int}")]
        public async Task<IActionResult> DeleteService(int serviceId, CancellationToken cancellationToken)
        {
            var result = await serviceService.DeleteService(serviceId, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}