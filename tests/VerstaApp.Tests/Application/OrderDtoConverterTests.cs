using FluentAssertions;
using NUnit.Framework;
using VerstaApp.Application.Orders.Mapping;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Tests.Application;

[TestFixture]
public class OrderDtoConverterTests
{
    [Test]
    public void ToDto_MapsAllFields()
    {
        var createdAt = new DateTime(2026, 4, 29, 9, 14, 22, DateTimeKind.Utc);
        var order = new Order
        {
            Id = Guid.Parse("8a4e1c6f-2b91-4d3a-9f17-5c8b2e9a1d4f"),
            Number = "DLV-0001",
            SenderCity = "Москва",
            SenderAddress = "ул. Тверская, 12",
            ReceiverCity = "Санкт-Петербург",
            ReceiverAddress = "Невский пр., 88",
            WeightKg = 24.5m,
            PickupDate = new DateOnly(2026, 5, 2),
            CreatedAtUtc = createdAt
        };

        var dto = OrderDtoConverter.ToDto(order);

        dto.Number.Should().Be(order.Number);
        dto.SenderCity.Should().Be(order.SenderCity);
        dto.SenderAddress.Should().Be(order.SenderAddress);
        dto.ReceiverCity.Should().Be(order.ReceiverCity);
        dto.ReceiverAddress.Should().Be(order.ReceiverAddress);
        dto.WeightKg.Should().Be(order.WeightKg);
        dto.PickupDate.Should().Be(order.PickupDate);
        dto.CreatedAtUtc.Should().Be(order.CreatedAtUtc);
    }
}
