using FluentValidation.TestHelper;
using NUnit.Framework;
using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Application.Orders.Validation;
using VerstaApp.Tests.Common;

namespace VerstaApp.Tests.Application;

[TestFixture]
public class CreateOrderRequestValidatorTests
{
    private static readonly DateTimeOffset Now = new(2026, 4, 29, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = new(2026, 4, 29);

    private static CreateOrderRequestValidator BuildValidator()
    {
        return new CreateOrderRequestValidator(new TestTimeProvider(Now));
    }

    private static CreateOrderRequest ValidRequest(DateOnly? pickupDate = null)
    {
        return new CreateOrderRequest
        {
            SenderCity = "Москва",
            SenderAddress = "ул. Тверская, 12",
            ReceiverCity = "Санкт-Петербург",
            ReceiverAddress = "Невский пр., 88",
            WeightKg = 24.5m,
            PickupDate = pickupDate ?? Today.AddDays(3)
        };
    }

    [Test]
    public void Valid_Passes()
    {
        var result = BuildValidator().TestValidate(ValidRequest());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void PickupDate_InThePast_Fails()
    {
        var result = BuildValidator().TestValidate(ValidRequest(Today.AddDays(-1)));
        result.ShouldHaveValidationErrorFor(x => x.PickupDate);
    }

    [Test]
    public void PickupDate_Today_Passes()
    {
        var result = BuildValidator().TestValidate(ValidRequest(Today));
        result.ShouldNotHaveValidationErrorFor(x => x.PickupDate);
    }
}
