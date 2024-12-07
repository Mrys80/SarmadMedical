using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.User;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;
using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Entities.Dto.Doctors;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class UserController(IHttpContextAccessor httpContextAccessor, IUserService userService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUser([FromBody] UserAddDto userAddDto, CancellationToken cancellationToken)
        {
            var result = await userService.AddUser(userAddDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateDto userUpdateDto,
            CancellationToken cancellationToken)
        {
            var result = await userService.UpdateUser(userUpdateDto, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetUser(CancellationToken cancellationToken)
        {
            var result = await userService.GetUser(cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> GetUserById(int id, CancellationToken cancellationToken)
        {
            var result = await userService.GetUserById(id, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllUsers([FromQuery] UserGetDto userGetDto,
            CancellationToken cancellationToken)
        {
            var result = await userService.GetAllUsers(userGetDto, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpDelete("[action]/{id:int}")]
        public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken)
        {
            var result = await userService.DeleteUser(id, CurrentUser, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        
        
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllDoctorsBySpecialityId([FromQuery] DoctorsGetDto doctorsGetDto,
            CancellationToken cancellationToken)
        {
            var result = await userService.GetAllDoctorsBySpecialityId(doctorsGetDto, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

    }
}