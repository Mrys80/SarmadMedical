using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.ServiceCategory;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class ServiceCategoryController(
        IHttpContextAccessor httpContextAccessor,
        IServiceCategoryService serviceCategoryService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddServiceCategory([FromBody] ServiceCategoryAddUpdateDto addUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await serviceCategoryService.AddServiceCategory(addUpdateDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]/{id:int}")]
        public async Task<IActionResult> UpdateServiceCategory(int id,
            [FromBody] ServiceCategoryAddUpdateDto addUpdateDto, CancellationToken cancellationToken)
        {
            var result = await serviceCategoryService.UpdateServiceCategory(id, addUpdateDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllServiceCategories([FromQuery] int serviceTypeId,
            CancellationToken cancellationToken)
        {
            var result = await serviceCategoryService.GetAllServiceCategories(serviceTypeId, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{serviceCategoryId:int}")]
        public async Task<IActionResult> DeleteServiceCategory(int serviceCategoryId,
            CancellationToken cancellationToken)
        {
            var result = await serviceCategoryService.DeleteServiceCategory(serviceCategoryId, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}