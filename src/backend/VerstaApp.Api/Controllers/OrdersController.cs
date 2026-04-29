using Microsoft.AspNetCore.Mvc;
using VerstaApp.Application.Common;
using VerstaApp.Application.Orders;
using VerstaApp.Application.Orders.Dtos;

namespace VerstaApp.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var dto = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByNumber), new { number = dto.Number }, dto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetList([FromQuery] GetOrdersQuery query, CancellationToken ct)
    {
        var result = await _service.GetListAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{number}")]
    public async Task<ActionResult<OrderDto>> GetByNumber([FromRoute] string number, CancellationToken ct)
    {
        var dto = await _service.GetByNumberAsync(new GetOrderByNumberQuery { Number = number }, ct);
        return Ok(dto);
    }
}
