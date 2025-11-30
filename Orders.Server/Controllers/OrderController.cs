using Microsoft.AspNetCore.Mvc;
using Orders.Server.Application.Cqrs.Dispatcher;
using Orders.Server.Application.Features.Orders.Commands.CreateOrder;
using Orders.Server.Application.Features.Orders.Queries.GetOrderDetails;
using Orders.Server.Application.Features.Orders.Queries.ListOrders;
using Orders.Server.Controllers.Dto;
using Orders.Server.Domain;

namespace Orders.Server.Controllers;

[ApiController]
[Route("order")]
public class OrderController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("{orderId:guid}")]
    [ResponseCache(Duration = 10 * 60 * 60, Location = ResponseCacheLocation.Any)]
    public async Task<ActionResult<GetOrderDetailsResult>> Get(Guid orderId, CancellationToken token)
    {
        var request = new GetOrderDetailsQuery(orderId);
        GetOrderDetailsResult? result = await dispatcher.QueryAsync(request, token);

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
        var listRequest = new ListOrdersQuery(request.Page, request.PageSize);
        PagedResult<OrderSummaryDto> orders = await dispatcher.QueryAsync(listRequest, token);

        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken token)
    {
        var createOrderCommand = new CreateOrderCommand(request.Content, request.Files);
        Guid orderId = await dispatcher.SendAsync(createOrderCommand, token);

        return CreatedAtAction(nameof(Get), new { orderId }, new { Id = orderId });
    }
}
