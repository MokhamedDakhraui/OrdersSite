using Microsoft.AspNetCore.Mvc;
using Orders.Server.Infrastructure.Services.Orders;
using System.ComponentModel.DataAnnotations;

namespace Orders.Server.Controllers;

[ApiController]
[Route("order")]
public class OrderController(IOrdersService ordersService) : ControllerBase
{
    [HttpGet("{orderId:guid}")]
    public async Task<ActionResult<OrderDetailsResult>> Get(Guid orderId, CancellationToken token)
    {
        var request = new OrderDetailsRequest(orderId);
        OrderDetailsResult? result = await ordersService.GetOrderDetailsAsync(request, token);

        if (result == null)
        {
            return NotFound(orderId);
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderSummaryDto>>> List(
        [FromQuery][Range(1, int.MaxValue)] int page = 1,
        [FromQuery][Range(1, int.MaxValue)] int pageSize = 20,
        CancellationToken token = default)
    {
        var request = new OrdersListRequest(page, pageSize);
        PagedResult<OrderSummaryDto> orders = await ordersService.ListOrdersAsync(request, token);

        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken token)
    {
        Guid orderId = await ordersService.CreateOrderAsync(request, token);

        return CreatedAtAction(nameof(Get), new { orderId }, new { Id = orderId });
    }
}
