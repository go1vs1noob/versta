using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using VerstaApp.Application.Common;
using VerstaApp.Application.Orders;
using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Application.Orders.Validation;
using VerstaApp.Domain.Orders;
using VerstaApp.Tests.Common;

namespace VerstaApp.Tests.Application;

[TestFixture]
public class OrderServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 4, 29, 12, 0, 0, TimeSpan.Zero);

    private static OrderService BuildService(TestAppDbContext db, TimeProvider tp)
    {
        return new OrderService(
            db,
            new CreateOrderRequestValidator(tp),
            new GetOrdersQueryValidator(),
            tp,
            NullLogger<OrderService>.Instance);
    }

    private static CreateOrderRequest ValidRequest()
    {
        return new CreateOrderRequest
        {
            SenderCity = "Москва",
            SenderAddress = "ул. Тверская, 12",
            ReceiverCity = "Санкт-Петербург",
            ReceiverAddress = "Невский пр., 88",
            WeightKg = 24.5m,
            PickupDate = new DateOnly(2026, 5, 2)
        };
    }

    private static Order Seed(
        string number,
        string senderCity = "Москва",
        string receiverCity = "Санкт-Петербург",
        decimal weightKg = 10m,
        DateOnly? pickupDate = null,
        DateTime? createdAtUtc = null)
    {
        return new Order
        {
            Id = Guid.NewGuid(),
            Number = number,
            SenderCity = senderCity,
            SenderAddress = "ул. Тверская, 12",
            ReceiverCity = receiverCity,
            ReceiverAddress = "Невский пр., 88",
            WeightKg = weightKg,
            PickupDate = pickupDate ?? new DateOnly(2026, 5, 1),
            CreatedAtUtc = createdAtUtc ?? new DateTime(2026, 4, 1, 9, 0, 0, DateTimeKind.Utc)
        };
    }

    [Test]
    public async Task CreateAsync_PersistsOrder()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        var tp = new TestTimeProvider(Now);
        var service = BuildService(db, tp);

        var dto = await service.CreateAsync(ValidRequest(), CancellationToken.None);

        dto.SenderCity.Should().Be("Москва");
        dto.CreatedAtUtc.Should().Be(Now.UtcDateTime);

        var persisted = await db.Orders.SingleAsync();
        persisted.Id.Should().NotBe(Guid.Empty);
        persisted.SenderCity.Should().Be("Москва");
        persisted.ReceiverCity.Should().Be("Санкт-Петербург");
    }

    [Test]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationException()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        var service = BuildService(db, new TestTimeProvider(Now));

        var invalid = new CreateOrderRequest
        {
            SenderCity = string.Empty,
            SenderAddress = "ул. Тверская, 12",
            ReceiverCity = "Санкт-Петербург",
            ReceiverAddress = "Невский пр., 88",
            WeightKg = 24.5m,
            PickupDate = new DateOnly(2026, 4, 28)
        };

        await FluentActions
            .Invoking(() => service.CreateAsync(invalid, CancellationToken.None))
            .Should().ThrowAsync<ValidationException>();
    }

    [Test]
    public async Task CreateAsync_WeightBelowMinimum_ThrowsValidationException()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        var service = BuildService(db, new TestTimeProvider(Now));

        var request = new CreateOrderRequest
        {
            SenderCity = "Москва",
            SenderAddress = "ул. Тверская, 12",
            ReceiverCity = "Санкт-Петербург",
            ReceiverAddress = "Невский пр., 88",
            WeightKg = 0.001m,
            PickupDate = new DateOnly(2026, 5, 2)
        };

        await FluentActions
            .Invoking(() => service.CreateAsync(request, CancellationToken.None))
            .Should().ThrowAsync<ValidationException>();
    }

    [Test]
    public async Task GetListAsync_ReturnsPagedResult_AppliesCityFilter()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        db.Orders.AddRange(
            Seed("DLV-0001", senderCity: "Москва"),
            Seed("DLV-0002", senderCity: "Казань"),
            Seed("DLV-0003", senderCity: "Москва"));
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var result = await service.GetListAsync(
            new GetOrdersQuery { SenderCity = "Москва" },
            CancellationToken.None);

        result.Total.Should().Be(2);
        result.Items.Should().HaveCount(2);
        result.Items.Select(i => i.Number).Should().BeEquivalentTo(new[] { "DLV-0001", "DLV-0003" });
    }

    [Test]
    public async Task GetListAsync_CityFilter_IsCaseInsensitive()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        db.Orders.Add(Seed("DLV-0001", senderCity: "Москва"));
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var result = await service.GetListAsync(
            new GetOrdersQuery { SenderCity = "москва" },
            CancellationToken.None);

        result.Total.Should().Be(1);
    }

    [Test]
    public async Task GetListAsync_AppliesWeightRange()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        db.Orders.AddRange(
            Seed("DLV-0001", weightKg: 5m),
            Seed("DLV-0002", weightKg: 15m),
            Seed("DLV-0003", weightKg: 25m));
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var result = await service.GetListAsync(
            new GetOrdersQuery { WeightFrom = 10m, WeightTo = 20m },
            CancellationToken.None);

        result.Total.Should().Be(1);
        result.Items.Single().Number.Should().Be("DLV-0002");
    }

    [Test]
    public async Task GetListAsync_AppliesPickupDateRange()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        db.Orders.AddRange(
            Seed("DLV-0001", pickupDate: new DateOnly(2026, 5, 1)),
            Seed("DLV-0002", pickupDate: new DateOnly(2026, 5, 5)),
            Seed("DLV-0003", pickupDate: new DateOnly(2026, 5, 10)));
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var result = await service.GetListAsync(
            new GetOrdersQuery
            {
                PickupDateFrom = new DateOnly(2026, 5, 4),
                PickupDateTo = new DateOnly(2026, 5, 6)
            },
            CancellationToken.None);

        result.Total.Should().Be(1);
        result.Items.Single().Number.Should().Be("DLV-0002");
    }

    [Test]
    public async Task GetListAsync_AppliesNumberSubstringFilter()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        db.Orders.AddRange(
            Seed("DLV-0001"),
            Seed("DLV-0102"),
            Seed("DLV-0205"));
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var result = await service.GetListAsync(
            new GetOrdersQuery { Number = "01" },
            CancellationToken.None);

        result.Items.Select(i => i.Number).Should().BeEquivalentTo(new[] { "DLV-0001", "DLV-0102" });
    }

    [Test]
    public async Task GetListAsync_RespectsPagination()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        for (var i = 1; i <= 7; i++)
        {
            db.Orders.Add(Seed(
                number: $"DLV-{i:D4}",
                createdAtUtc: new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc).AddHours(i)));
        }
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var page1 = await service.GetListAsync(new GetOrdersQuery { Page = 1, PageSize = 5 }, CancellationToken.None);
        var page2 = await service.GetListAsync(new GetOrdersQuery { Page = 2, PageSize = 5 }, CancellationToken.None);

        page1.Total.Should().Be(7);
        page1.Items.Should().HaveCount(5);
        page1.Items.First().Number.Should().Be("DLV-0007");

        page2.Total.Should().Be(7);
        page2.Items.Should().HaveCount(2);
        page2.Items.Last().Number.Should().Be("DLV-0001");
    }

    [Test]
    public async Task GetByNumberAsync_NotFound_ThrowsNotFoundException()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        var service = BuildService(db, new TestTimeProvider(Now));

        await FluentActions
            .Invoking(() => service.GetByNumberAsync(
                new GetOrderByNumberQuery { Number = "DLV-9999" },
                CancellationToken.None))
            .Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task GetByNumberAsync_Found_ReturnsDto()
    {
        await using var db = InMemoryAppDbContextFactory.Create();
        db.Orders.Add(Seed("DLV-0042", senderCity: "Казань"));
        await db.SaveChangesAsync();

        var service = BuildService(db, new TestTimeProvider(Now));

        var dto = await service.GetByNumberAsync(
            new GetOrderByNumberQuery { Number = "DLV-0042" },
            CancellationToken.None);

        dto.Number.Should().Be("DLV-0042");
        dto.SenderCity.Should().Be("Казань");
    }

}
