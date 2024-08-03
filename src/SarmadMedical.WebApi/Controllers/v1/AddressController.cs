using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Address;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class AddressController(
        IHttpContextAccessor httpContextAccessor,
        IAddressService addressService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddAddress([FromBody] AddressAddDto addressAddDto,
            CancellationToken cancellationToken)
        {
            var result = await addressService.AddAddress(addressAddDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateAddress([FromBody] AddressUpdateDto addressUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await addressService.UpdateAddress(addressUpdateDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> GetAddressById(int id, CancellationToken cancellationToken)
        {
            var result = await addressService.GetAddressById(id, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllAddress(CancellationToken cancellationToken)
        {
            var result = await addressService.GetAllAddress(cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> DeleteAddress(int id, CancellationToken cancellationToken)
        {
            var result = await addressService.DeleteHealthBank(id, CurrentUser , cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
