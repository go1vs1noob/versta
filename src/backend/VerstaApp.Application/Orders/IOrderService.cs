using VerstaApp.Application.Common;
using VerstaApp.Application.Orders.Dtos;

namespace VerstaApp.Application.Orders;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct);

    Task<PagedResult<OrderListItemDto>> GetListAsync(GetOrdersQuery query, CancellationToken ct);

    Task<OrderDto> GetByNumberAsync(GetOrderByNumberQuery query, CancellationToken ct);
}
