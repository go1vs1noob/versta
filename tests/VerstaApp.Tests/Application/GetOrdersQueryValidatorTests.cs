using FluentValidation.TestHelper;
using NUnit.Framework;
using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Application.Orders.Validation;

namespace VerstaApp.Tests.Application;

[TestFixture]
public class GetOrdersQueryValidatorTests
{
    private static GetOrdersQueryValidator BuildValidator()
    {
        return new GetOrdersQueryValidator();
    }

    [Test]
    public void Default_Valid()
    {
        var result = BuildValidator().TestValidate(new GetOrdersQuery());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void WeightFrom_GreaterThan_WeightTo_Fails()
    {
        var result = BuildValidator().TestValidate(new GetOrdersQuery { WeightFrom = 50m, WeightTo = 10m });
        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Test]
    public void PickupDateFrom_GreaterThan_PickupDateTo_Fails()
    {
        var result = BuildValidator().TestValidate(new GetOrdersQuery
        {
            PickupDateFrom = new DateOnly(2026, 5, 10),
            PickupDateTo = new DateOnly(2026, 5, 1)
        });
        result.ShouldHaveValidationErrorFor(x => x);
    }
}
