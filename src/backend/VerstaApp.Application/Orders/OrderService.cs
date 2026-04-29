using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VerstaApp.Application.Abstractions;
using VerstaApp.Application.Common;
using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Application.Orders.Mapping;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Application.Orders;

public sealed class OrderService : IOrderService
{
    private readonly IAppDbContext _db;
    private readonly IValidator<CreateOrderRequest> _createValidator;
    private readonly IValidator<GetOrdersQuery> _listValidator;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IAppDbContext db,
        IValidator<CreateOrderRequest> createValidator,
        IValidator<GetOrdersQuery> listValidator,
        TimeProvider timeProvider,
        ILogger<OrderService> logger)
    {
        _db = db;
        _createValidator = createValidator;
        _listValidator = listValidator;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);

        _logger.LogInformation(
            "Creating order: senderCity={SenderCity}, receiverCity={ReceiverCity}, weightKg={WeightKg}, pickupDate={PickupDate}.",
            request.SenderCity, request.ReceiverCity, request.WeightKg, request.PickupDate);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            SenderCity = request.SenderCity,
            SenderAddress = request.SenderAddress,
            ReceiverCity = request.ReceiverCity,
            ReceiverAddress = request.ReceiverAddress,
            WeightKg = request.WeightKg,
            PickupDate = request.PickupDate,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Order created: id={OrderId}, number={Number}.", order.Id, order.Number);

        return OrderDtoConverter.ToDto(order);
    }

    public async Task<PagedResult<OrderListItemDto>> GetListAsync(GetOrdersQuery query, CancellationToken ct)
    {
        await _listValidator.ValidateAndThrowAsync(query, ct);

        _logger.LogDebug(
            "Querying orders: page={Page}, pageSize={PageSize}, number={Number}, senderCity={SenderCity}, receiverCity={ReceiverCity}, weightFrom={WeightFrom}, weightTo={WeightTo}, pickupDateFrom={PickupDateFrom}, pickupDateTo={PickupDateTo}.",
            query.Page, query.PageSize, query.Number, query.SenderCity, query.ReceiverCity,
            query.WeightFrom, query.WeightTo, query.PickupDateFrom, query.PickupDateTo);

        IQueryable<Order> q = _db.Orders;

        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            var pattern = query.Number.ToLower();
            q = q.Where(o => o.Number.ToLower().Contains(pattern));
        }

        if (!string.IsNullOrWhiteSpace(query.SenderCity))
        {
            var pattern = query.SenderCity.ToLower();
            q = q.Where(o => o.SenderCity.ToLower().Contains(pattern));
        }

        if (!string.IsNullOrWhiteSpace(query.ReceiverCity))
        {
            var pattern = query.ReceiverCity.ToLower();
            q = q.Where(o => o.ReceiverCity.ToLower().Contains(pattern));
        }

        if (query.WeightFrom is not null)
        {
            q = q.Where(o => o.WeightKg >= query.WeightFrom);
        }

        if (query.WeightTo is not null)
        {
            q = q.Where(o => o.WeightKg <= query.WeightTo);
        }

        if (query.PickupDateFrom is not null)
        {
            q = q.Where(o => o.PickupDate >= query.PickupDateFrom);
        }

        if (query.PickupDateTo is not null)
        {
            q = q.Where(o => o.PickupDate <= query.PickupDateTo);
        }

        var total = await q.CountAsync(ct);

        var items = await q
            .OrderByDescending(o => o.CreatedAtUtc)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(o => new OrderListItemDto
            {
                Number = o.Number,
                SenderCity = o.SenderCity,
                ReceiverCity = o.ReceiverCity,
                WeightKg = o.WeightKg,
                PickupDate = o.PickupDate
            })
            .ToListAsync(ct);

        _logger.LogDebug("Orders fetched: total={Total}, returned={Returned}.", total, items.Count);

        return new PagedResult<OrderListItemDto>
        {
            Items = items,
            Total = total,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<OrderDto> GetByNumberAsync(GetOrderByNumberQuery query, CancellationToken ct)
    {
        _logger.LogDebug("Querying order by number: {Number}.", query.Number);

        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Number == query.Number, ct);

        if (order is null)
        {
            _logger.LogDebug("Order not found: {Number}.", query.Number);
            throw new NotFoundException($"Заказ с номером {query.Number} не найден.");
        }

        return OrderDtoConverter.ToDto(order);
    }
}
