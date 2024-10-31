using Microsoft.AspNetCore.Mvc;
using SarmadMedical.Entities.Dto.Order;
using SarmadMedical.Services.Abstracts;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebApi.Controllers.v1
{
    [ApiVersion("1")]
    public class OrderController(
        IHttpContextAccessor httpContextAccessor,
        IOrderService orderService)
        : BaseController(httpContextAccessor)
    {
        [HttpPost("[action]")]
        public async Task<IActionResult> SubmitOrder([FromBody] OrderAddDto orderAddDto, CancellationToken cancellationToken)
        {
            var result = await orderService.SubmitOrder(CurrentUser, orderAddDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> MyOrders([FromQuery] OrderGetDto orderGetDto, CancellationToken cancellationToken)
        {
            var result = await orderService.MyOrders(CurrentUser, orderGetDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> AllOrders([FromQuery] OrderGetDto orderGetDto, CancellationToken cancellationToken)
        {
            var result = await orderService.AllOrders(orderGetDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("[action]/{orderId:int}")]
        public async Task<IActionResult> AddOrderDoer(int orderId, [FromBody] OrderDetailDto orderDetailDto, CancellationToken cancellationToken)
        {
            var result = await orderService.AddOrderDoer(orderId, orderDetailDto, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> OrderDetail(int id, CancellationToken cancellationToken)
        {
            var result = await orderService.OrderDetail(id, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
