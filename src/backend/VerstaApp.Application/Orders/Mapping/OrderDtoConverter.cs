using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Application.Orders.Mapping;

public static class OrderDtoConverter
{
    public static OrderDto ToDto(Order order)
    {
        return new OrderDto
        {
            Number = order.Number,
            SenderCity = order.SenderCity,
            SenderAddress = order.SenderAddress,
            ReceiverCity = order.ReceiverCity,
            ReceiverAddress = order.ReceiverAddress,
            WeightKg = order.WeightKg,
            PickupDate = order.PickupDate,
            CreatedAtUtc = order.CreatedAtUtc
        };
    }
}
