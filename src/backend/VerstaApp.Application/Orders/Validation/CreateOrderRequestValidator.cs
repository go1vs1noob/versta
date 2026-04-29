using FluentValidation;
using VerstaApp.Application.Orders.Dtos;
using VerstaApp.Domain.Orders;

namespace VerstaApp.Application.Orders.Validation;

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    private readonly TimeProvider _timeProvider;

    public CreateOrderRequestValidator(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;

        RuleFor(x => x.SenderCity)
            .NotEmpty().WithMessage("Город отправителя обязателен.")
            .MaximumLength(OrderConstants.CityMaxLength).WithMessage($"Город отправителя не может быть длиннее {OrderConstants.CityMaxLength} символов.");

        RuleFor(x => x.SenderAddress)
            .NotEmpty().WithMessage("Адрес отправителя обязателен.")
            .MaximumLength(OrderConstants.AddressMaxLength).WithMessage($"Адрес отправителя не может быть длиннее {OrderConstants.AddressMaxLength} символов.");

        RuleFor(x => x.ReceiverCity)
            .NotEmpty().WithMessage("Город получателя обязателен.")
            .MaximumLength(OrderConstants.CityMaxLength).WithMessage($"Город получателя не может быть длиннее {OrderConstants.CityMaxLength} символов.");

        RuleFor(x => x.ReceiverAddress)
            .NotEmpty().WithMessage("Адрес получателя обязателен.")
            .MaximumLength(OrderConstants.AddressMaxLength).WithMessage($"Адрес получателя не может быть длиннее {OrderConstants.AddressMaxLength} символов.");

        RuleFor(x => x.WeightKg)
            .GreaterThanOrEqualTo(OrderConstants.WeightMin).WithMessage($"Вес должен быть не меньше {OrderConstants.WeightMin} кг.")
            .LessThanOrEqualTo(OrderConstants.WeightMax).WithMessage($"Вес не может превышать {OrderConstants.WeightMax} кг.")
            .PrecisionScale(OrderConstants.WeightPrecision, OrderConstants.WeightScale, false)
            .WithMessage($"Вес может иметь не более {OrderConstants.WeightScale} знаков после запятой.");

        RuleFor(x => x.PickupDate)
            .Must(BeTodayOrLater).WithMessage("Дата забора не может быть в прошлом.");
    }

    private bool BeTodayOrLater(DateOnly pickupDate)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        return pickupDate >= today;
    }
}
