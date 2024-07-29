using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.HomeCareCategory;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class HomeCareCategoryController(
        IHttpContextAccessor httpContextAccessor,
        IHomeCareCategoryService homeCareCategoryService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddHomeCareCategory([FromBody] HomeCareCategoryAddDto homeCareCategoryAddDto, CancellationToken cancellationToken)
        {
            var result = await homeCareCategoryService.AddHomeCareCategory(homeCareCategoryAddDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateHomeCareCategory([FromBody] HomeCareCategoryUpdateDto homeCareCategoryUpdateDto, CancellationToken cancellationToken)
        {
            var result = await homeCareCategoryService.UpdateHomeCareCategory(homeCareCategoryUpdateDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllHomeCareCategories(CancellationToken cancellationToken)
        {
            var result = await homeCareCategoryService.GetAllHomeCareCategories(cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> DeleteHomeCareCategory(int id, CancellationToken cancellationToken)
        {
            var result = await homeCareCategoryService.DeleteHomeCareCategory(id, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
