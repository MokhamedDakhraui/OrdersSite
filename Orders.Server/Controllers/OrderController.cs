using Microsoft.AspNetCore.Mvc;
using Orders.Server.Controllers.Dto;
using Orders.Server.Infrastructure.Services.Orders;

namespace Orders.Server.Controllers;

[ApiController]
[Route("order")]
public class OrderController(IOrdersService ordersService) : ControllerBase
{
    [HttpGet("{orderId:guid}")]
    [ResponseCache(Duration = 10 * 60 * 60, Location = ResponseCacheLocation.Any)]
    public async Task<ActionResult<OrderDetailsResult>> Get(Guid orderId, CancellationToken token)
    {
        var request = new OrderDetailsCommand(orderId);
        OrderDetailsResult? result = await ordersService.GetOrderDetailsAsync(request, token);

        if (result == null)
        {
            return NotFound(orderId);
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderSummaryDto>>> List(
        PagedListRequest request,
        CancellationToken token = default)
    {
        var listRequest = new OrdersListCommand(request.Page, request.PageSize);
        PagedResult<OrderSummaryDto> orders = await ordersService.ListOrdersAsync(listRequest, token);

        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken token)
    {
        var createOrderCommand = new CreateOrderCommand(request.Content, request.Files);
        Guid orderId = await ordersService.CreateOrderAsync(createOrderCommand, token);

        return CreatedAtAction(nameof(Get), new { orderId }, new { Id = orderId });
    }
}
