using VerstaApp.Application.Common;

namespace VerstaApp.Application.Orders.Dtos;

public sealed class GetOrdersQuery
{
    public string? Number { get; init; }
    public string? SenderCity { get; init; }
    public string? ReceiverCity { get; init; }
    public decimal? WeightFrom { get; init; }
    public decimal? WeightTo { get; init; }
    public DateOnly? PickupDateFrom { get; init; }
    public DateOnly? PickupDateTo { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = PaginationConstants.DefaultPageSize;
}
